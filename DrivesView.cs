/* DrivesView.cs
 * 
 * 
 * File created on: 17.07.2006
 * Version        : 0.1
 * 
 * 
 * Copyright (C) 2006 Andreas Groß (contact: sinusarts@gmx.net)
 * 
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2 of the License, or
 * (at your option) any later version.
 * 	
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; if not, write to the Free Software
 * Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA  02111-1307  USA
 */


using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using MediaPortal.GUI.Library;
using MediaPortal.Util;
using MediaPortal.Dialogs;
using FileExplorer.Dialogs;
using FileExplorer.Preview;
using FileIO = Microsoft.VisualBasic.FileIO;
using System.Runtime.InteropServices;
using MediaPortal.Configuration;
using MediaPortal.GUI.Pictures;
using WindowPlugins.GUITVSeries;
using MediaPortal.Plugins.MovingPictures;
using System.Management;
using System.DirectoryServices;
using System.IO;

namespace FileExplorer
{
  #region Structs
  public struct Drive
  {
    public string Path;
    public string TypeDescription;
    public int Type;
  }

  public struct FileInfo
  {
    public string Path;
    public string Name;
    public float SizeInByte;
    public float SizeInKB;
    public float SizeInMB;
    public float SizeInGB;
    public string LastChanged;
    public string CreatedOn;
    public string LastRead;
    public bool ReadOnly;
    public bool Hidden;
    public bool SystemFile;
    public bool Encrypted;
    public bool Compressed;
  }

  public struct PathInfo
  {
    public string Name;
    public string Path;
    public string CreatedOn;
    public string LastChanged;
    public string LastRead;
    public bool ReadOnly;
    public bool Hidden;
    public bool SystemFile;
    public bool Encrypted;
    public bool Compressed;
  }

  public struct Info
  {
    public FileInfo File;
    public PathInfo Path;
    public bool IsPath;

    public bool IsFile
    {
      get { return !IsPath; }
      set { IsPath = !value; }
    }
  }
  #endregion

  #region Enums
  enum RecycleFlags : uint
  {
    SHERB_NOCONFIRMATION = 0x00000001,
    SHERB_NOPROGRESSUI = 0x00000002,
    SHERB_NOSOUND = 0x00000004
  }
  #endregion

  /// <summary>
  /// Description of DrivesView.
  /// </summary>
  public class DrivesView
  {
    [DllImport("Shell32.dll", CharSet = CharSet.Unicode)]
    static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, RecycleFlags dwFlags);

    #region static members
    [DllImport(".\\Plugins\\Windows\\Compression.dll")]
    private static extern bool CompressFile(string file);

    [DllImport(".\\Plugins\\Windows\\Compression.dll")]
    private static extern bool UncompressFile(string file);

    [DllImport("kernel32.dll")]
    private static extern int SetFileAttributes(string filename, System.UInt32 dwFileAttributes);

    private static readonly System.UInt32 FILE_ATTRIBUTE_NORMAL = 0x00000080;
    private static readonly System.UInt32 FILE_ATTRIBUTE_HIDDEN = 0x00000002;
    private static readonly System.UInt32 FILE_ATTRIBUTE_READONLY = 0x00000001;
    private static readonly System.UInt32 FILE_ATTRIBUTE_SYSTEM = 0x00000004;
    #endregion

    #region vars
    private int lstId;
    private int winId;
    private int lblId;
    private int lblDirId;

    private string currentPath = null;
    private string currentDrive = null;
    private List<Drive> drives = null;
    private List<Info> currentPathList = null;

    private List<Info> selectedList = null;

    private bool showExtensions;
    private bool trashcan;
    private bool showAllFiles;
    private bool showSystemFiles;
    private bool showSystemDirs;
    private bool selectionMode = false;

    private DrivesView secondView = null;

    private List<string> lstFiles = null;

    private GUIDialogOperation dlgOp = null;

    #endregion

    #region ctor
    public DrivesView(int windowID, int guiListViewControlID, int infoLabelID, int dirLabelID)
    {
      this.lstId = guiListViewControlID;
      this.winId = windowID;
      this.lblId = infoLabelID;
      this.lblDirId = dirLabelID;

      CreateDrivesList();
      // SetStandardValues();
      SetStandardValues(this.lstId);
      LoadPath();
      FillListControl();
    }
    #endregion

    #region private members
    private void CreateDrivesList()
    {
      drives = new List<Drive>();

      foreach (string d in Environment.GetLogicalDrives())
      {
        Drive drv = new Drive();
        drv.Path = d;
        drv.Type = Utils.getDriveType(d);

        if (drv.Type == Constants.DriveTypes.CD_DVD)
        {
          //					drv.TypeDescription = "CD/DVD Drive";
          drv.TypeDescription = Constants.View.CD;
        }
        else if (drv.Type == Constants.DriveTypes.FIXED)
        {
          //					drv.TypeDescription = "HDD";
          drv.TypeDescription = Constants.View.HDD;
        }
        else if (drv.Type == Constants.DriveTypes.RAMDISK)
        {
          //					drv.TypeDescription = "RamDisk";
          drv.TypeDescription = Constants.View.RAMDISK;
        }
        else if (drv.Type == Constants.DriveTypes.REMOTEDISK)
        {
          //					drv.TypeDescription = "Network Drive";
          drv.TypeDescription = Constants.View.NETWORK;
        }
        else if (drv.Type == Constants.DriveTypes.REMOVEABLE)
        {
          //					drv.TypeDescription = "Removeable";
          drv.TypeDescription = Constants.View.REMOVEABLE;
        }

        drives.Add(drv);
      }
    }

    private void SetStandardValues(int lstId)
    {
      SetStandardValues();
      string DefaultPath = String.Empty;
      XmlConfig XmlConfig = new XmlConfig();

      if (lstId == Constants.ControlIDs.LISTBOX_LEFT)
      {
        DefaultPath = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.DEFAULTFOLDERLEFT, String.Empty);
      }
      else
      {
        DefaultPath = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.DEFAULTFOLDERRIGHT, String.Empty);
      }

      if (DefaultPath != String.Empty)
      {
        currentPath = DefaultPath;
      }
    }

    private void SetStandardValues()
    {
      foreach (Drive d in drives)
      {
        if (d.Type == Constants.DriveTypes.FIXED)
        {
          currentDrive = d.Path;
          currentPath = d.Path;

          break;
        }
      }

      showExtensions = Constants.SetupForm.valueStandards[0];
      trashcan = Constants.SetupForm.valueStandards[1];
      showAllFiles = Constants.SetupForm.valueStandards[2];
      showSystemFiles = Constants.SetupForm.valueStandards[3];
      showSystemDirs = Constants.SetupForm.valueStandards[4];
      SelectionMode = false;
    }

    private bool LoadPath()
    {
      selectedList = null;
      string[] files = null;
      try
      {
        files = Directory.GetFileSystemEntries(currentPath);
      }
      catch (Exception e)
      {
        ExceptionViewer.ShowException(e);
        return false;
      }

      currentPathList = new List<Info>();

      foreach (string s in files)
      {
        Info info = new Info();

        if (File.Exists(s))
        {
          System.IO.FileInfo fi = new System.IO.FileInfo(s);

          info.IsFile = true;
          info.File.Name = GetFilename(s);
          info.File.Path = GetPath(s);
          info.File.CreatedOn = fi.CreationTime.ToString();
          info.File.LastChanged = fi.LastWriteTime.ToString();
          info.File.LastRead = fi.LastAccessTime.ToString();
          info.File.SizeInByte = (float)fi.Length;
          info.File.SizeInKB = info.File.SizeInByte / 1024;
          info.File.SizeInMB = info.File.SizeInKB / 1024;
          info.File.SizeInGB = info.File.SizeInMB / 1024;

          info.File.Hidden = this.IsHiddenAttribute(fi.Attributes);
          info.File.ReadOnly = this.IsReadOnlyAttribute(fi.Attributes);
          info.File.SystemFile = this.IsSystemAttribute(fi.Attributes);
          info.File.Compressed = this.IsCompressedAttribute(fi.Attributes);
          info.File.Encrypted = this.IsEncryptedAttribute(fi.Attributes);
        }
        else
        {
          DirectoryInfo di = new DirectoryInfo(s);

          info.IsPath = true;
          info.Path.Name = GetFilename(s);
          info.Path.Path = s;
          info.Path.CreatedOn = di.CreationTime.ToString();
          info.Path.LastChanged = di.LastWriteTime.ToString();
          info.Path.LastRead = di.LastAccessTime.ToString();
          info.Path.Hidden = this.IsHiddenAttribute(di.Attributes);
          info.Path.ReadOnly = this.IsReadOnlyAttribute(di.Attributes);
          info.Path.SystemFile = this.IsSystemAttribute(di.Attributes);
          info.Path.Compressed = this.IsCompressedAttribute(di.Attributes);
          info.Path.Encrypted = this.IsEncryptedAttribute(di.Attributes);
        }

        currentPathList.Add(info);
      }
      currentPathList = currentPathList.OrderBy(e => e.Path.Name).ThenBy(y=>y.File.Name).ToList();
      return true;
    }

    private void FillListControl()
    {
      GUIControl.ClearControl(winId, lstId);
      string path = Utils.RemoveTrailingSlash(currentPath);

      if (!currentPath.Equals(currentDrive))
      {
        GUIListItem item = new GUIListItem("..");
        item.Path = GetPath(currentPath);

        Utils.SetDefaultIcons(item);
        GUIControl.AddListItemControl(winId, lstId, item);
      }

      foreach (Info info in currentPathList)
      {
        if (info.IsPath)
        {
          bool b = true;

          if ((!this.showAllFiles) && (info.Path.Hidden))
          {
            b = false;
          }

          if ((!this.showSystemDirs) && (info.Path.SystemFile))
          {
            b = false;
          }

          if (b)
          {
            GUIListItem item = new GUIListItem(info.Path.Name);
            item.IsFolder = true;
            item.Path = info.Path.Path;
            item.MusicTag = info;

            Utils.SetDefaultIcons(item);
            GUIControl.AddListItemControl(winId, lstId, item);
          }
        }
      }

      foreach (Info info in currentPathList)
      {
        if (info.IsFile)
        {
          bool b = true;

          if ((!this.showAllFiles) && (info.File.Hidden))
          {
            b = false;
          }

          if ((!this.showSystemFiles) && (info.File.SystemFile))
          {
            b = false;
          }

          if (b)
          {
            GUIListItem item = new GUIListItem(info.File.Name);
            item.IsFolder = false;
            item.Path = info.File.Path;
            item.Label2 = Utils.GetSize((long)info.File.SizeInByte);
            item.MusicTag = info;

            GUIControl.AddListItemControl(winId, lstId, item);
          }
        }
      }

      //			string cf = "Folder: ";
      //string cf = Constants.View.FOLDER;
      string cf = String.Empty;
      /*
      if (currentPath.Length > 50)
      {
          cf += currentDrive + "..\\" + GetFilename(currentPath);
      }
      else
      {
          cf += currentPath;
      }
      */
      cf += currentPath;

      // Setting property for skinners.. SetControlLabel does not work so well when using with FadeLabel with <wrapString> :/
      SetFileExplorerProperty("CurrentDir", cf);
      GUIControl.SetControlLabel(winId, lblDirId, cf);
    }
    #endregion

    #region public members
    public void Update()
    {
      Update(true);
    }
    
    public void Update(bool updateSecondView)
    {
      LoadPath();
      FillListControl();
      if (updateSecondView) // && SecondView.currentDrive == currentDrive && SecondView.currentPath == currentPath)
        SecondView.Update(false);
    }

    #region menu id constants
    private struct MenuIDs
    {
      public const int SelectDrive = 0;
      public const int BrowseNetwrok = 1;
      public const int Copy = 2;
      public const int Move = 3;
      public const int Delete = 4;
      public const int Rename = 5;
      public const int CreateDirectory = 6;
      public const int EncryptDecrypt = 7;
      public const int CompressUncomopress = 8;
      public const int HideUnhide = 9;
      public const int ReadOnlyFlag = 10;
      public const int AudioPlaylist = 11;
      public const int VideoPlayList = 12;
      public const int AddToAudioPlaylist = 13;
      public const int AddToVideoPlaylist = 14;
      public const int SelectAll = 15;
      public const int DisableSelections = 16;
      public const int SelectionMode = 17;
      public const int EmptyRecycleBin = 18;
    }
    #endregion

    public void ShowMenu()
    {
      GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      mnu.Reset();
      /*			mnu.SetHeading("Menu");
                  mnu.Add("Select Drive");
                  mnu.Add("Copy");
                  mnu.Add("Move");
                  mnu.Add("Delete");
                  mnu.Add("Rename");
                  mnu.Add("Create directory");
                  mnu.Add("Encrypt/Decrypt (NTFS only)");
                  mnu.Add("Compress/Uncompress (NTFS only)");
                  mnu.Add("Hide/Unhide");
                  mnu.Add("Add/Remove readonly flag"); */
      mnu.SetHeading(Constants.View.MENU);
      mnu.Add(Constants.View.SELECTDRIVE);
      mnu.Add(Constants.View.BROWSENETWORK);
      mnu.Add(Constants.Dialog.COPY);   // was already defined in Dialog 
      mnu.Add(Constants.Dialog.MOVE);   // was already defined in Dialog
      mnu.Add(Constants.Dialog.DELETE); // was already defined in Dialog
      mnu.Add(Constants.View.RENAME);
      mnu.Add(Constants.View.CREATEDIR);
      mnu.Add(Constants.View.ENCRYPT2);
      mnu.Add(Constants.View.COMPRESS3);
      mnu.Add(Constants.View.HIDEUNHIDE);
      mnu.Add(Constants.View.ADDREADONLY);

      if (selectedList == null)
      {
        /*				mnu.Add("Create Audioplaylist from Directory");
                        mnu.Add("Create Videoplaylist from Directory");
                        mnu.Add("Add to Audioplaylist");
                        mnu.Add("Add to Videoplaylist"); */
        mnu.Add(Constants.View.CREATEAUDIODIR);
        mnu.Add(Constants.View.CREATEVIDEODIR);
        mnu.Add(Constants.Dialog.ADDAUDIO); // was already defined in Dialog
        mnu.Add(Constants.Dialog.ADDVIDEO); // was already defined in Dialog
      }
      else
      {
        /*				mnu.Add("Create Audioplaylist from selected files/directories");
                        mnu.Add("Create Videoplaylist from selected files/directories");
                        mnu.Add("Add selected files/directories to Audioplaylist");
                        mnu.Add("Add selected files/directories to Videoplaylist"); */
        mnu.Add(Constants.View.CREATEAUDIOSEL);
        mnu.Add(Constants.View.CREATEVIDEOSEL);
        mnu.Add(Constants.View.ADDAUDIOSEL);
        mnu.Add(Constants.View.ADDVIDEOSEL);
      }

      //			mnu.Add("Select All");
      //			mnu.Add("Disable selections");
      mnu.Add(Constants.View.SELECTALL);
      mnu.Add(Constants.View.DISABLESEL);

      if (selectionMode)
      {
        //				mnu.Add("Disable selection mode");
        mnu.Add(Constants.View.DISABLESELMODE);
      }
      else
      {
        //				mnu.Add("Enable selection mode");
        mnu.Add(Constants.View.ENABLESELMODE);
      }

      mnu.Add(Constants.Dialog.EMPTYRECYCLEBIN);

      if (selectedList == null)
      {
        if (IsMPTVSeriesEnabled())
          {
            mnu.Add(Constants.View.TVSIMPORTPATH);
          }
        if (IsMovPicsEnabled())
        {
          mnu.Add(Constants.View.MOVPICSIMPORTPATH);
        }
      }

      mnu.DoModal(GUIWindowManager.ActiveWindow);

      if (mnu.SelectedLabelText == Constants.View.TVSIMPORTPATH)
      {
        AddToMPTVSeries();
      }
      if (mnu.SelectedLabelText == Constants.View.MOVPICSIMPORTPATH)
      {
        AddToMovPics();
      }

      switch (mnu.SelectedLabel)
      {

        case MenuIDs.SelectDrive:
          {
            SelectDrive();
            break;
          }
        case MenuIDs.BrowseNetwrok:
          {
              BrowseNetwork();
              break;
          }
        case MenuIDs.Copy:
          {
            Copy();
            break;
          }
        case MenuIDs.Move:
          {
            Move();
            break;
          }
        case MenuIDs.Delete:
          {
            Delete();
            break;
          }
        case MenuIDs.Rename:
          {
            Rename();
            break;
          }
        case MenuIDs.CreateDirectory:
          {
            CreateDirectory();
            break;
          }
        case MenuIDs.EncryptDecrypt:
          {
            EncryptDecrypt();
            break;
          }
        case MenuIDs.CompressUncomopress:
          {
            CompressUncompress();
            break;
          }
        case MenuIDs.HideUnhide:
          {
            HideUnhide();
            break;
          }
        case MenuIDs.ReadOnlyFlag:
          {
            SetRemoveReadOnlyFlag();
            break;
          }
        case MenuIDs.AudioPlaylist:
          {
            if (selectedList == null)
            {
              CreateAudioPlaylist();
            }
            else
            {
              CreateAudioPlaylistFromSelectedFiles();
            }
            break;
          }
        case MenuIDs.VideoPlayList:
          {
            if (selectedList == null)
            {
              CreateVideoPlaylist();
            }
            else
            {
              CreateVideoPlaylistFromSelectedFiles();
            }
            break;
          }
        case MenuIDs.AddToAudioPlaylist:
          {
            if (selectedList == null)
            {
              AddToAudioPlaylist();
            }
            else
            {
              AddSelectedFilesToAudioPlaylist();
            }
            break;
          }
        case MenuIDs.AddToVideoPlaylist:
          {
            if (selectedList == null)
            {
              AddToVideoPlaylist();
            }
            else
            {
              AddSelectedFilesToVideoPlaylist();
            }
            break;
          }
        case MenuIDs.SelectAll:
          {
            SelectAll();
            break;
          }
        case MenuIDs.DisableSelections:
          {
            DeleteSelections();
            break;
          }
        case MenuIDs.SelectionMode:
          {
            SelectionMode = !SelectionMode;
            break;
          }
        case MenuIDs.EmptyRecycleBin:
          {
            EmptyRecycleBin();
            break;
          }
      }
    }
    #endregion

    #region Operations
    #region Select Drive routines
    private void SelectDrive()
    {
      GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      mnu.Reset();
      //			mnu.SetHeading("Select drive");
      mnu.SetHeading(Constants.View.SELECTDRIVE);

      foreach (Drive d in drives)
      {
        mnu.Add(d.Path + " " + d.TypeDescription);
      }

      mnu.DoModal(GUIWindowManager.ActiveWindow);

      int i = 0;
      foreach (Drive d in drives)
      {
        if (i == mnu.SelectedLabel)
        {
          currentDrive = d.Path;
          currentPath = d.Path;

          LoadPath();
          FillListControl();

          return;
        }

        i++;
      }
    }
    #endregion

    #region Browse Netwrok routines
    private void BrowseNetwork()
    {
        GUIDialogMenu dlg = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
        dlg.Reset();
        dlg.SetHeading(Constants.View.BROWSENETWORK);
        SelectQuery query = new SelectQuery("Win32_ComputerSystem");
        ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);
        string Workgroup = "";
        foreach (ManagementObject mo in searcher.Get())
        {
            Workgroup = mo["domain"] as string;
        }
        DirectoryEntry entryPC;
        entryPC = new DirectoryEntry();
        entryPC.Path = "WinNT://" + Workgroup;
        foreach (DirectoryEntry child in entryPC.Children)
        {
            if (child.Name != "Schema")
                dlg.Add(child.Name);
        }
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        string PCName = dlg.SelectedLabelText;
        dlg.Reset();
        dlg.SetHeading(Constants.View.SELECTSHARE);
        var path = string.Format(@"\\{0}\root\cimv2", PCName);
        var q = "select * from win32_share";
        var worker = new ManagementObjectSearcher(path, q);
        var shares = worker.Get();
        foreach (ManagementObject share in shares)
        {
          dlg.Add(share[Constants.View.NAME].ToString());
        }
        dlg.DoModal(GUIWindowManager.ActiveWindow);
        currentDrive = string.Format("\\\\{0}\\{1}", PCName, dlg.SelectedLabelText);
        currentPath = string.Format("\\\\{0}\\{1}", PCName, dlg.SelectedLabelText);
        LoadPath();
        FillListControl();

    }
    #endregion

    #region Copy routines
    private void Copy()
    {
      if (selectedList == null)
      {
        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();

        if (!item.IsFolder)
        {
          //					dlg.SetHeading("Copy File");
          dlg.SetHeading(Constants.Operation.COPYFILE);
          //					dlg.SetLine(1, "\"" + item.Label + "\"");
          dlg.SetLine(1, "\"" + item.Label + "\"");
          //					dlg.SetLine(2, "From: " + Path);
          dlg.SetLine(2, Constants.Operation.FROM + Path);
          //					dlg.SetLine(3, "To: " + secondView.Path);
          dlg.SetLine(3, Constants.Dialog.TO + secondView.Path); // already defined in Dialog
          dlg.DoModal(GUIWindowManager.ActiveWindow);

          if (dlg.IsConfirmed)
          {
            CopySingleFile(CombinePathAndFilename(item.Path, item.Label), CombinePathAndFilename(secondView.Path, item.Label));
            secondView.Update();
          }
        }
        else
        {
          //					dlg.SetHeading("Copy Directory");
          dlg.SetHeading(Constants.Operation.COPYDIR);
          //					dlg.SetLine(1, "\"" + item.Label + "\"");
          dlg.SetLine(1, "\"" + item.Label + "\"");
          //					dlg.SetLine(2, "From: " + Path);
          dlg.SetLine(2, Constants.Operation.FROM + Path);
          //					dlg.SetLine(3, "To: " + secondView.Path);
          dlg.SetLine(3, Constants.Dialog.TO + secondView.Path); // already defined in Dialog
          dlg.DoModal(GUIWindowManager.ActiveWindow);

          if (dlg.IsConfirmed)
          {
            ShowDialogOperation(GUIDialogOperation.DialogType.COPY);
            CopyDirectory(item.Path, CombinePathAndFilename(secondView.Path, GetFilename(item.Path)));
            secondView.Update();
            dlgOp.Close();
          }
        }
      }
      else
      {
        foreach (Info info in selectedList)
        {
          if (info.IsPath)
          {
            ShowDialogOperation(GUIDialogOperation.DialogType.COPY);
            CopyDirectory(info.Path.Path, CombinePathAndFilename(secondView.Path, GetFilename(info.Path.Path)));
            dlgOp.Close();
          }
          else
          {
            CopySingleFile(CombinePathAndFilename(info.File.Path, info.File.Name), CombinePathAndFilename(secondView.Path, info.File.Name), true);
          }
        }

        secondView.Update();
      }
    }

    private void CopySingleFile(string scr, string dest)
    {
      CopySingleFile(scr, dest, false);
    }

    private void CopySingleFile(string src, string dest, bool showDlg)
    {
      if (File.Exists(dest))
      {
        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();
        //				dlg.SetHeading("Copying file");
        dlg.SetHeading(Constants.Operation.COPYINGFILE);
        //                dlg.SetLine(1, "The file \"" + GetFilename(src) + "\"");
        dlg.SetLine(1, Constants.Operation.THEFILE + "\"" + GetFilename(src) + "\"");
        //                dlg.SetLine(2, "already exists!");
        dlg.SetLine(2, Constants.Operation.ALREADYEXIST);
        //                dlg.SetLine(3, "Do you want to overwrite it?");
        dlg.SetLine(3, Constants.Operation.OVERWRITE);
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        if (!dlg.IsConfirmed)
        {
          return;
        }

        FileIO.FileSystem.DeleteFile(dest, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin);
      }

      try
      {
        if (showDlg)
        {
          ShowDialogOperation(GUIDialogOperation.DialogType.COPY);
          dlgOp.SetCurrentFile(GetFilename(src));
          dlgOp.SetToPath(GetPath(dest));
          //dlgOp.Show(winId);
        }
        File.Copy(src, dest);
        if (showDlg) dlgOp.Close();
      }
      catch (Exception e)
      {
        ExceptionViewer.ShowException(e);
      }
    }

    private void CopyDirectory(string scr, string dest)
    {
      string[] files = null;

      try
      {
        Directory.CreateDirectory(dest);
        files = Directory.GetFileSystemEntries(scr);
      }
      catch (Exception e)
      {
        ExceptionViewer.ShowException(e);
      }

      foreach (string s in files)
      {
        if (File.Exists(s))
        {
          dlgOp.SetToPath(dest);
          dlgOp.SetCurrentFile(GetFilename(s));
          CopySingleFile(s, CombinePathAndFilename(dest, GetFilename(s)));
        }
        else
        {
          CopyDirectory(s, CombinePathAndFilename(dest, GetFilename(s)));
        }
      }
    }
    #endregion

    #region Move routines
    private void Move()
    {
      if (selectedList == null)
      {
        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();

        if (!item.IsFolder)
        {
          //					dlg.SetHeading("Move File");
          dlg.SetHeading(Constants.Operation.MOVEFILE);
          //					dlg.SetLine(1, "\"" + item.Label + "\"");
          dlg.SetLine(1, "\"" + item.Label + "\"");
          //					dlg.SetLine(2, "From: " + Path);
          dlg.SetLine(2, Constants.Operation.FROM + Path);
          //					dlg.SetLine(3, "To: " + secondView.Path);
          dlg.SetLine(3, Constants.Dialog.TO + secondView.Path); // already defined in Dialog
          dlg.DoModal(GUIWindowManager.ActiveWindow);

          if (dlg.IsConfirmed)
          {
            MoveSingleFile(CombinePathAndFilename(item.Path, item.Label), CombinePathAndFilename(secondView.Path, item.Label));
            Update();
            secondView.Update();
          }
        }
        else
        {
          //					dlg.SetHeading("Move Directory");
          dlg.SetHeading(Constants.Operation.MOVEDIR);
          //					dlg.SetLine(1, "\"" + item.Label + "\"");
          dlg.SetLine(1, "\"" + item.Label + "\"");
          //					dlg.SetLine(2, "From: " + Path);
          dlg.SetLine(2, Constants.Operation.FROM + Path);
          //					dlg.SetLine(3, "To: " + secondView.Path);
          dlg.SetLine(3, Constants.Dialog.TO + secondView.Path); // already defined in Dialog
          dlg.DoModal(GUIWindowManager.ActiveWindow);

          if (dlg.IsConfirmed)
          {
            ShowDialogOperation(GUIDialogOperation.DialogType.MOVE);
            MoveDirectory(item.Path, CombinePathAndFilename(secondView.Path, GetFilename(item.Path)));
            Update();
            secondView.Update();
            dlgOp.Close();
          }
        }
      }
      else
      {
        foreach (Info info in selectedList)
        {
          if (info.IsPath)
          {
            ShowDialogOperation(GUIDialogOperation.DialogType.MOVE);
            MoveDirectory(info.Path.Path, CombinePathAndFilename(secondView.Path, GetFilename(info.Path.Path)));
            dlgOp.Close();
          }
          else
          {
            MoveSingleFile(CombinePathAndFilename(info.File.Path, info.File.Name), CombinePathAndFilename(secondView.Path, info.File.Name));
          }
        }

        secondView.Update();
      }
    }

    private void MoveSingleFile(string src, string dest)
    {
      if (File.Exists(dest))
      {
        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();
        /*				dlg.SetHeading("Moving file");
                        dlg.SetLine(1, "The file \"" + GetFilename(src) + "\"");
                        dlg.SetLine(2, "already exists!");
                        dlg.SetLine(3, "Do you want to overwrite it?"); */
        dlg.SetHeading(Constants.Operation.MOVINGFILE);
        dlg.SetLine(1, Constants.Operation.THEFILE + "\"" + GetFilename(src) + "\"");
        dlg.SetLine(2, Constants.Operation.ALREADYEXIST);
        dlg.SetLine(3, Constants.Operation.OVERWRITE);
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        if (!dlg.IsConfirmed)
        {
          return;
        }
      }

      try
      {
        File.Move(src, dest);
      }
      catch (Exception e)
      {
        ExceptionViewer.ShowException(e);
      }
    }

    private void MoveDirectory(string scr, string dest)
    {
      if (Directory.Exists(dest))
      {
        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();
        /*				dlg.SetHeading("Moving directory");
                        dlg.SetLine(1, "The directory \"" + GetFilename(dest) + "\"");
                        dlg.SetLine(2, "already exists!");
                        dlg.SetLine(3, "Do you want to overwrite it?"); */
        dlg.SetHeading(Constants.Operation.MOVINGDIR);
        dlg.SetLine(1, Constants.Operation.THEDIR + "\"" + GetFilename(dest) + "\"");
        dlg.SetLine(2, Constants.Operation.ALREADYEXIST);
        dlg.SetLine(3, Constants.Operation.OVERWRITE);
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        if (!dlg.IsConfirmed)
        {
          return;
        }
      }

      if (this.Drive.Equals(secondView.Drive))
      {
        dlgOp.SetCurrentFile("*.*");
        dlgOp.SetToPath(dest);

        try
        {
          Directory.Move(scr, dest);
        }
        catch (Exception e)
        {
          ExceptionViewer.ShowException(e);
        }
      }
      else
      {
        CopyDirectory(scr, dest);
        FileIO.FileSystem.DeleteDirectory(scr, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin);
      }
    }
    #endregion

    #region Delete routines
    public void Delete()
    {
      if (selectedList != null)
      {
        Info[] info = new Info[selectedList.Count];
        selectedList.CopyTo(info);
        selectedList = null;

        for (int i = 0; i < info.Length; i++)
        {
          if (info[i].IsPath)
          {
            ShowDialogOperation(GUIDialogOperation.DialogType.DELETE);
            DeleteDirectory(info[i].Path.Path);
            dlgOp.Close();
          }
          else
          {
            DeleteSingleFile(CombinePathAndFilename(info[i].File.Path, info[i].File.Name));
          }
        }

        Update();
        return;
      }

      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      if (item.IsFolder)
      {
        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();
        /*				dlg.SetHeading("Delete directory");
                        dlg.SetLine(1, "Do you really want to delete");
                        dlg.SetLine(2, "the directory \"" + item.Label + "\"?"); */
        dlg.SetHeading(Constants.Operation.DELETEDIR);
        dlg.SetLine(1, Constants.Operation.WANTDELETE);
        dlg.SetLine(2, LowercaseFirst(Constants.Operation.THEDIR) + "\"" + item.Label + "\"?");
        dlg.SetLine(3, " ");
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        bool b = dlg.IsConfirmed;

        if ((b) && (!this.DeleteFilesToTrashcan))
        {
          dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
          dlg.Reset();
          /*					dlg.SetHeading("Delete directory");
                              dlg.SetLine(1, "Do you really want to delete");
                              dlg.SetLine(2, "the directory \"" + item.Label + "\"?");
                              dlg.SetLine(3, "After deleting the directory CANNOT BE RESTORED!"); */
          dlg.SetHeading(Constants.Operation.DELETEDIR);
          dlg.SetLine(1, Constants.Operation.WANTDELETE);
          dlg.SetLine(2, LowercaseFirst(Constants.Operation.THEDIR) + "\"" + item.Label + "\"?");
          dlg.SetLine(3, Constants.Operation.AFTERDELETE);
          dlg.DoModal(GUIWindowManager.ActiveWindow);

          b = dlg.IsConfirmed;
        }

        if (b)
        {
          ShowDialogOperation(GUIDialogOperation.DialogType.DELETE);
          DeleteDirectory(item.Path);

          dlgOp.Close();
          Update();
        }
      }
      else
      {
        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();
        /*				dlg.SetHeading("Delete file");
                        dlg.SetLine(1, "Do you really want to delete");
                        dlg.SetLine(2, "the file \"" + item.Label + "\"?"); */
        dlg.SetHeading(Constants.Operation.DELETEFILE);
        dlg.SetLine(1, Constants.Operation.WANTDELETE);
        dlg.SetLine(2, LowercaseFirst(Constants.Operation.THEFILE) + "\"" + item.Label + "\"?");
        dlg.SetLine(3, " ");
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        bool b = dlg.IsConfirmed;

        if ((b) && (!this.DeleteFilesToTrashcan))
        {
          dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
          dlg.Reset();
          /*					dlg.SetHeading("Delete file");
                              dlg.SetLine(1, "Do you really want to delete");
                              dlg.SetLine(2, "the file \"" + item.Label + "\"?");
                              dlg.SetLine(3, "After deleting the file CANNOT BE RESTORED!"); */
          dlg.SetHeading(Constants.Operation.DELETEFILE);
          dlg.SetLine(1, Constants.Operation.WANTDELETE);
          dlg.SetLine(2, LowercaseFirst(Constants.Operation.THEFILE) + "\"" + item.Label + "\"?");
          dlg.SetLine(3, Constants.Operation.AFTERDELETE);
          dlg.DoModal(GUIWindowManager.ActiveWindow);

          b = dlg.IsConfirmed;
        }

        if (b)
        {
          DeleteSingleFile(CombinePathAndFilename(item.Path, item.Label));
          Update();
        }
      }
    }

    private void DeleteDirectory(string dir)
    {
      if (this.DeleteFilesToTrashcan)
      {
        dlgOp.SetCurrentFile(dir + "\\*.*");

        try
        {
          FileIO.FileSystem.DeleteDirectory(dir, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin);
        }
        catch (Exception e)
        {
          ExceptionViewer.ShowException(e);
        }
      }
      else
      {
        dlgOp.SetCurrentFile(dir + "\\*.*");

        try
        {
          FileIO.FileSystem.DeleteDirectory(dir, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently);
        }
        catch (Exception e)
        {
          ExceptionViewer.ShowException(e);
        }
      }
    }

    private void DeleteSingleFile(string file)
    {
      if (this.DeleteFilesToTrashcan)
      {
        try
        {
          FileIO.FileSystem.DeleteFile(file, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin);
        }
        catch (Exception e)
        {
          ExceptionViewer.ShowException(e);
        }
      }
      else
      {
        try
        {
          FileIO.FileSystem.DeleteFile(file, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently);
        }
        catch (Exception e)
        {
          ExceptionViewer.ShowException(e);
        }
      }
    }
    #endregion

    #region Rename routines
    private void Rename()
    {
      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      VirtualKeyboard keyboard = (VirtualKeyboard)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_VIRTUAL_KEYBOARD);
      keyboard.Reset();
      keyboard.Text = item.Label;
      keyboard.DoModal(GUIWindowManager.ActiveWindow);

      if (keyboard.IsConfirmed)
      {
        foreach (Info info in currentPathList)
        {
          if (item.IsFolder)
          {
            if (info.IsPath)
            {
              if (info.Path.Name.Equals(item.Label))
              {
                try
                {
                  Directory.Move(SanitizePath(info.Path.Path), CombinePathAndFilename(GetPath(SanitizePath(info.Path.Path)), keyboard.Text));
                }
                catch (Exception)
                {
                  GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
                  dlg.Reset();
                  //									dlg.SetHeading("Error");
                  //									dlg.SetLine(2, "Cannot rename directory \"" + item.Label + "\"!");
                  dlg.SetHeading(Constants.Operation.ERROR);
                  dlg.SetLine(1, Constants.Operation.CANTRENAMEDIR + "\"" + item.Label + "\"!");
                  dlg.DoModal(GUIWindowManager.ActiveWindow);
                }

                Update();
              }
            }
          }
          else
          {
            if ((!item.IsFolder) && (info.IsFile))
            {
              if (info.File.Name.Equals(item.Label))
              {
                try
                {
                  File.Move(CombinePathAndFilename(info.File.Path, info.File.Name), CombinePathAndFilename(info.File.Path, keyboard.Text));
                }
                catch (Exception)
                {
                  GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
                  dlg.Reset();
                  //									dlg.SetHeading("Error");
                  //									dlg.SetLine(2, "Cannot rename file \"" + item.Label + "\"!");
                  dlg.SetHeading(Constants.Operation.ERROR);
                  dlg.SetLine(1, Constants.Operation.CANTRENAMEFILE + "\"" + item.Label + "\"!");
                  dlg.DoModal(GUIWindowManager.ActiveWindow);
                }

                Update();
              }
            }
          }
        }
      }
    }
    #endregion

    #region Create Directory routines
    private void CreateDirectory()
    {
      VirtualKeyboard keyboard = (VirtualKeyboard)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_VIRTUAL_KEYBOARD);
      keyboard.Reset();
      //			keyboard.Text = "New Folder";
      keyboard.Text = Constants.Operation.NEWFOLDER;
      keyboard.DoModal(GUIWindowManager.ActiveWindow);

      if (keyboard.IsConfirmed)
      {
        try
        {
          Directory.CreateDirectory(CombinePathAndFilename(currentPath, keyboard.Text));
          Update();
        }
        catch (Exception)
        {
          GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
          dlg.Reset();
          //					dlg.SetHeading("Error");
          //					dlg.SetLine(2, "Cannot create the directory \"" + keyboard.Text + "\"!");
          dlg.SetHeading(Constants.Operation.ERROR);
          dlg.SetLine(1, Constants.Operation.CANTCREATEDIR + "\"" + keyboard.Text + "\"!");
          dlg.DoModal(GUIWindowManager.ActiveWindow);
        }
      }
    }
    #endregion

    #region Selection routines
    private void SelectAll()
    {
      GUIListItem item = null;
      Info info;

      selectedList = new List<Info>();

      int count = GUIControl.GetItemCount(winId, lstId);
      for (int i = 0; i < count; i++)
      {
        item = GUIControl.GetListItem(winId, lstId, i);
        if (item != null && !item.Label.Equals("..") && item.MusicTag != null)
        {
          item.IsRemote = true;
          info = (Info)item.MusicTag;
          selectedList.Add(info);
        }
      }

      SelectionMode = false;

      /*
      foreach (Info info in currentPathList)
      {
          item = GUIControl.GetListItem(winId, lstId, i);
          if (item.Label.Equals(".."))
          {
              i++;
              item = GUIControl.GetListItem(winId, lstId, i);
          }

          item.IsRemote = true;
          selectedList.Add(info);

          i++;
      }
      */
    }

    private void DeleteSelections()
    {
      GUIListItem item = null;

      int count = GUIControl.GetItemCount(winId, lstId);
      for (int i = 0; i < count; i++)
      {
        item = GUIControl.GetListItem(winId, lstId, i);
        if (item != null)
        {
          item.IsRemote = false;
        }
      }

      /*
      for (int i = 0; i < currentPathList.Count; i++)
      {
          item = GUIControl.GetListItem(winId, lstId, i);
          item.IsRemote = false;
      }
      */

      selectedList = null;

      SelectionMode = false;
    }
    #endregion

    #region Encryption routines
    private void EncryptDecrypt()
    {
      if (selectedList != null)
      {
        foreach (Info info in selectedList)
        {
          if (info.IsPath)
          {
            EncryptDecryptDirectory(info.Path.Path, !info.Path.Encrypted);
          }
          else
          {
            if (info.File.Encrypted)
            {
              try
              {
                File.Decrypt(CombinePathAndFilename(info.File.Path, info.File.Name));
              }
              catch (Exception e)
              {
                ExceptionViewer.ShowException(e);
              }
            }
            else
            {
              try
              {
                File.Encrypt(CombinePathAndFilename(info.File.Path, info.File.Name));
              }
              catch (Exception e)
              {
                ExceptionViewer.ShowException(e);
              }
            }
          }
        }

        Update();
        return;
      }

      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      if (!item.IsFolder)
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsFile)
          {
            if (info.File.Name.Equals(item.Label))
            {
              if (info.File.Encrypted)
              {
                try
                {
                  File.Decrypt(CombinePathAndFilename(info.File.Path, info.File.Name));
                }
                catch (Exception e)
                {
                  ExceptionViewer.ShowException(e);
                }
              }
              else
              {
                try
                {
                  File.Encrypt(CombinePathAndFilename(info.File.Path, info.File.Name));
                }
                catch (Exception e)
                {
                  ExceptionViewer.ShowException(e);
                }
              }

              Update();
              return;
            }
          }
        }
      }
      else
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsPath)
          {
            if (info.Path.Name.Equals(item.Label))
            {
              GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
              dlg.Reset();
              /*							dlg.SetHeading("Encrypton/Decryption");
                                          dlg.SetLine(1, "Do you wish to change the encryption status");
                                          dlg.SetLine(2, "for all subdirectories and files in current");
                                          dlg.SetLine(3, "folder?"); */
              dlg.SetHeading(Constants.Operation.ENCRYPTDECRYPT);
              dlg.SetLine(1, Constants.Operation.CHANGEENCRYPT);
              dlg.SetLine(2, Constants.Operation.ALLSUBDIR);
              dlg.SetLine(3, Constants.Operation.CURRENTFOLDER);
              dlg.DoModal(GUIWindowManager.ActiveWindow);

              if (dlg.IsConfirmed)
              {
                if (info.Path.Encrypted)
                {
                  ShowDialogOperation(GUIDialogOperation.DialogType.DECRYPT);
                }
                else
                {
                  ShowDialogOperation(GUIDialogOperation.DialogType.ENCRYPT);
                }
                EncryptDecryptDirectory(item.Path, !info.Path.Encrypted);
                dlgOp.Close();
              }
              else
              {
                if (info.Path.Encrypted)
                {
                  File.Decrypt(item.Path);
                }
                else
                {
                  File.Encrypt(item.Path);
                }
              }

              LoadPath();
              FillListControl();
            }
          }
        }
      }
    }

    private void EncryptDecryptDirectory(string path, bool encrypt)
    {
      if (encrypt)
      {
        File.Encrypt(path);
      }
      else
      {
        File.Decrypt(path);
      }

      string[] files = Directory.GetFileSystemEntries(path);

      foreach (string s in files)
      {
        if (File.Exists(s))
        {
          if (encrypt)
          {
            dlgOp.SetCurrentFile(GetFilename(s));
            dlgOp.SetPath(GetPath(s));
            File.Encrypt(s);
          }
          else
          {
            dlgOp.SetCurrentFile(GetFilename(s));
            dlgOp.SetPath(GetPath(s));
            File.Decrypt(s);
          }
        }
        else
        {
          EncryptDecryptDirectory(s, encrypt);
        }
      }
    }
    #endregion

    #region Compress routines
    private void CompressUncompress()
    {
      if (selectedList != null)
      {
        foreach (Info info in selectedList)
        {
          if (info.IsPath)
          {
            CompressUncompressDirectory(info.Path.Path, !info.Path.Compressed, true);
          }
          else
          {
            if (info.File.Compressed)
            {
              UncompressFile(CombinePathAndFilename(info.File.Path, info.File.Name));
            }
            else
            {
              CompressFile(CombinePathAndFilename(info.File.Path, info.File.Name));
            }
          }
        }

        Update();
        return;
      }

      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      if (!item.IsFolder)
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsFile)
          {
            if (info.File.Name.Equals(item.Label))
            {
              bool b;

              if (info.File.Compressed)
              {
                b = UncompressFile(CombinePathAndFilename(info.File.Path, info.File.Name));
              }
              else
              {
                b = CompressFile(CombinePathAndFilename(info.File.Path, info.File.Name));
              }

              if (!b)
              {
                //								ExceptionViewer.ShowDialog("You cannot compress a file or directory", "on an non NTFS drive.");
                ExceptionViewer.ShowDialog(Constants.Exceptions.COMPRESS1, Constants.Exceptions.COMPRESS2);
                return;
              }

              Update();
              return;
            }
          }
        }
      }
      else
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsPath)
          {
            if (info.Path.Name.Equals(item.Label))
            {
              GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
              dlg.Reset();
              /*							dlg.SetHeading("Compress/Uncompress");
                                          dlg.SetLine(1, "Do you wish to change the compression status");
                                          dlg.SetLine(2, "for all subdirectories and files in current");
                                          dlg.SetLine(3, "folder?"); */
              dlg.SetHeading(Constants.View.COMPRESS3);
              dlg.SetLine(1, Constants.Operation.CHANGECOMPRESS);
              dlg.SetLine(2, Constants.Operation.ALLSUBDIR);
              dlg.SetLine(3, Constants.Operation.CURRENTFOLDER);
              dlg.DoModal(GUIWindowManager.ActiveWindow);

              if (dlg.IsConfirmed)
              {
                CompressUncompressDirectory(item.Path, !info.Path.Compressed, true);
              }
              else
              {
                CompressUncompressDirectory(item.Path, !info.Path.Compressed, false);
              }

              Update();
            }
          }
        }
      }
    }

    private void CompressUncompressDirectory(string path, bool compress, bool subfolders)
    {
      string[] files = null;

      if (subfolders)
      {
        files = Directory.GetFileSystemEntries(path);
      }
      else
      {
        files = Directory.GetFiles(path);
      }

      foreach (string f in files)
      {
        if (File.Exists(f))
        {
          if (compress)
          {
            CompressFile(f);
          }
          else
          {
            UncompressFile(f);
          }
        }
        else
        {
          CompressUncompressDirectory(f, compress, subfolders);
        }
      }
    }
    #endregion

    #region Hide routines
    private void HideUnhide()
    {
      if (selectedList != null)
      {
        GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
        mnu.Reset();
        /*				mnu.SetHeading("Hide/Unhide selected files/directories");
                        mnu.Add("Hide selected files");
                        mnu.Add("Unhide selected files");
                        mnu.Add("Cancel"); */
        mnu.SetHeading(Constants.Operation.HIDEUNHIDESELECT);
        mnu.Add(Constants.Operation.HIDESELECT);
        mnu.Add(Constants.Operation.UNHIDESELECT);
        mnu.Add(Constants.SetupForm.CANCEL);
        mnu.DoModal(winId);

        bool hide;
        int type;
        switch (mnu.SelectedLabel)
        {
          case 0:
            hide = true;
            type = (int)GUIDialogOperation.DialogType.HIDE;
            break;
          case 1:
            hide = false;
            type = (int)GUIDialogOperation.DialogType.UNHIDE;
            break;
          default:
            return;
        }

        foreach (Info info in selectedList)
        {
          if (info.IsFile)
          {
            DrivesView.SetFileAttributes(CombinePathAndFilename(info.File.Path, info.File.Name), this.CreateFileAtributes2(hide, info.File.SystemFile, info.File.ReadOnly));
          }
          else
          {
            ShowDialogOperation((GUIDialogOperation.DialogType)type);
            HideUnhideDirectory(info.Path.Path, hide);
            dlgOp.Close();
          }
        }

        Update();
        return;
      }

      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      if (!item.IsFolder)
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsFile)
          {
            if (info.File.Name.Equals(item.Label))
            {
              DrivesView.SetFileAttributes(CombinePathAndFilename(SanitizePath(info.File.Path), info.File.Name), this.CreateFileAtributes2(!info.File.Hidden, info.File.SystemFile, info.File.ReadOnly));
              Update();
              return;
            }
          }
        }
      }
      else
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsPath)
          {
            if (info.Path.Name.Equals(item.Label))
            {
              GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
              dlg.Reset();
              /*							dlg.SetHeading("Hide/Unhide");
                                          dlg.SetLine(1, "Do you wish to change the hide status");
                                          dlg.SetLine(2, "for all subdirectories and files in current");
                                          dlg.SetLine(3, "folder?"); */
              dlg.SetHeading(Constants.View.HIDEUNHIDE);
              dlg.SetLine(1, Constants.Operation.CHANGEHIDE);
              dlg.SetLine(2, Constants.Operation.ALLSUBDIR);
              dlg.SetLine(3, Constants.Operation.CURRENTFOLDER);
              dlg.DoModal(GUIWindowManager.ActiveWindow);

              if (dlg.IsConfirmed)
              {
                if (info.Path.Hidden)
                {
                  ShowDialogOperation(GUIDialogOperation.DialogType.UNHIDE);
                }
                else
                {
                  ShowDialogOperation(GUIDialogOperation.DialogType.HIDE);
                }
                HideUnhideDirectory(item.Path, !info.Path.Hidden);
                dlgOp.Close();
              }
              else
              {
                DrivesView.SetFileAttributes(item.Path, this.CreateFileAtributes2(!info.Path.Hidden, info.Path.SystemFile, info.Path.ReadOnly));
              }

              Update();
            }
          }
        }
      }
    }

    private void HideUnhideDirectory(string path, bool hidden)
    {
      DirectoryInfo di = new DirectoryInfo(path);
      bool systemfile = this.IsSystemAttribute(di.Attributes);
      //bool compressed = this.IsCompressedAttribute(di.Attributes);
      bool readOnly = this.IsReadOnlyAttribute(di.Attributes);
      //System.IO.File.SetAttributes(path, this.CreateFileAtributes(hidden, compressed, systemfile, readOnly));
      DrivesView.SetFileAttributes(path, this.CreateFileAtributes2(hidden, systemfile, readOnly));

      string[] files = Directory.GetFileSystemEntries(path);

      foreach (string s in files)
      {
        if (File.Exists(s))
        {
          System.IO.FileInfo fi = new System.IO.FileInfo(s);
          if (this.IsHiddenAttribute(fi.Attributes) != hidden)
          {
            dlgOp.SetCurrentFile(GetFilename(s));
            dlgOp.SetPath(GetPath(s));

            systemfile = this.IsSystemAttribute(di.Attributes);
            //compressed = this.IsCompressedAttribute(di.Attributes);
            readOnly = this.IsReadOnlyAttribute(di.Attributes);
            //System.IO.File.SetAttributes(s, this.CreateFileAtributes(hidden, compressed, systemfile, readOnly));
            DrivesView.SetFileAttributes(s, this.CreateFileAtributes2(hidden, systemfile, readOnly));
          }
        }
        else
        {
          HideUnhideDirectory(s, hidden);
        }
      }
    }
    #endregion

    #region Readonly flag routines
    private void SetRemoveReadOnlyFlag()
    {
      if (selectedList != null)
      {
        GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
        mnu.Reset();
        /*				mnu.SetHeading("Set/Remove readonly flags from selected files/directories");
                        mnu.Add("Set readonly flags");
                        mnu.Add("Remove readonly flags");
                        mnu.Add("Cancel"); */
        mnu.SetHeading(Constants.Operation.SETREMOVEFLAGS);
        mnu.Add(Constants.Operation.SETFLAGS);
        mnu.Add(Constants.Operation.REMOVEFLAGS);
        mnu.Add(Constants.SetupForm.CANCEL);
        mnu.DoModal(winId);

        bool readOnly;
        int type;
        switch (mnu.SelectedLabel)
        {
          case 0:
            readOnly = true;
            type = (int)GUIDialogOperation.DialogType.READONLY_FLAG_ADD;
            break;
          case 1:
            readOnly = false;
            type = (int)GUIDialogOperation.DialogType.READONLY_FLAG_REMOVE;
            break;
          default:
            return;
        }

        foreach (Info info in selectedList)
        {
          if (info.IsFile)
          {
            DrivesView.SetFileAttributes(CombinePathAndFilename(info.File.Path, info.File.Name), this.CreateFileAtributes2(info.File.Hidden, info.File.SystemFile, readOnly));
          }
          else
          {
            ShowDialogOperation((GUIDialogOperation.DialogType)type);
            ReadOnlyFlagDirectory(info.Path.Path, readOnly);
            dlgOp.Close();
          }
        }

        Update();
        return;
      }

      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      if (!item.IsFolder)
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsFile)
          {
            if (info.File.Name.Equals(item.Label))
            {
              DrivesView.SetFileAttributes(CombinePathAndFilename(SanitizePath(info.File.Path), info.File.Name), this.CreateFileAtributes2(info.File.Hidden, info.File.SystemFile, !info.File.ReadOnly));
              Update();
              return;
            }
          }
        }
      }
      else
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsPath)
          {
            if (info.Path.Name.Equals(item.Label))
            {
              GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
              dlg.Reset();
              /*							dlg.SetHeading("Set/Remove readonly flag");
                                          dlg.SetLine(1, "Do you wish to change the readonly flag");
                                          dlg.SetLine(2, "for all subdirectories and files in current");
                                          dlg.SetLine(3, "folder?"); */
              dlg.SetHeading(Constants.Operation.SETREMOVEFLAG);
              dlg.SetLine(1, Constants.Operation.CHANGEFLAG);
              dlg.SetLine(2, Constants.Operation.ALLSUBDIR);
              dlg.SetLine(3, Constants.Operation.CURRENTFOLDER);
              dlg.DoModal(GUIWindowManager.ActiveWindow);

              if (dlg.IsConfirmed)
              {
                if (info.Path.ReadOnly)
                {
                  ShowDialogOperation(GUIDialogOperation.DialogType.READONLY_FLAG_REMOVE);
                }
                else
                {
                  ShowDialogOperation(GUIDialogOperation.DialogType.READONLY_FLAG_ADD);
                }
                ReadOnlyFlagDirectory(item.Path, !info.Path.ReadOnly);
                dlgOp.Close();
              }
              else
              {
                DrivesView.SetFileAttributes(item.Path, this.CreateFileAtributes2(info.Path.Hidden, info.Path.SystemFile, !info.Path.ReadOnly));
              }

              Update();
            }
          }
        }
      }
    }

    private void ReadOnlyFlagDirectory(string path, bool readOnly)
    {
      DirectoryInfo di = new DirectoryInfo(path);
      bool systemfile = this.IsSystemAttribute(di.Attributes);
      bool hidden = this.IsHiddenAttribute(di.Attributes);
      DrivesView.SetFileAttributes(path, this.CreateFileAtributes2(hidden, systemfile, readOnly));

      string[] files = Directory.GetFileSystemEntries(path);

      foreach (string s in files)
      {
        if (File.Exists(s))
        {
          System.IO.FileInfo fi = new System.IO.FileInfo(s);
          if (this.IsReadOnlyAttribute(fi.Attributes) != readOnly)
          {
            dlgOp.SetCurrentFile(GetFilename(s));
            dlgOp.SetPath(GetPath(s));

            systemfile = this.IsSystemAttribute(di.Attributes);
            hidden = this.IsHiddenAttribute(di.Attributes);
            DrivesView.SetFileAttributes(s, this.CreateFileAtributes2(hidden, systemfile, readOnly));
          }
        }
        else
        {
          ReadOnlyFlagDirectory(s, readOnly);
        }
      }
    }
    #endregion

    #region CreatePlaylistRoutines
    private void CreateAudioPlaylist()
    {
      VirtualKeyboard keyboard = (VirtualKeyboard)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_VIRTUAL_KEYBOARD);
      keyboard.Reset();
      //			keyboard.Text = "New Audio Playlist";
      keyboard.Text = Constants.Playlist.NEWAUDIOPLAYLIST;
      keyboard.DoModal(GUIWindowManager.ActiveWindow);

      if (keyboard.IsConfirmed)
      {
        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();
        /*				dlg.SetHeading("Create Audio Playlist");
                        dlg.SetLine(1, "Would you like to include all audio files of");
                        dlg.SetLine(2, "the current folder's subdirectories?"); */
        dlg.SetHeading(Constants.Dialog.CREATEAUDIO);
        dlg.SetLine(1, Constants.Playlist.INCLUDEAUDIOFILES);
        dlg.SetLine(2, Constants.Playlist.CURRENTFOLDERSUBDIR);
        if (item.IsFolder)
        {
          dlg.SetLine(3, "(" + CombinePathAndFilename(currentPath, item.Label) + ")");
        }
        else
        {
          dlg.SetLine(3, "(" + currentPath + ")");
        }
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        ShowDialogOperation(GUIDialogOperation.DialogType.AUDIO_PLAYLIST_CREATE);
        if (dlg.IsConfirmed)
        {
          CreateAudioPlaylist(item.Path, keyboard.Text + ".m3u", true);
        }
        else
        {
          CreateAudioPlaylist(item.Path, keyboard.Text + ".m3u", false);
        }
        dlgOp.Close();
      }
    }

    private void CreateAudioPlaylist(string path, string plsFilename, bool subfolders)
    {
      /*ArrayList*/
      lstFiles = new List<string>();
      //dlgOp.SetCurrentFile(GetFilename("Reading files . . ."));
      //			dlgOp.SetText("Reading files . . .");
      dlgOp.SetText(Constants.Dialog.READFILE);
      ReadDirectories(path, subfolders, Utils.AudioExtensions);

      if (lstFiles.Count == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("Create Audio Playlist");
                        dlg.SetLine(1, "No audio files found!"); */
        dlg.SetHeading(Constants.Dialog.CREATEAUDIO);
        dlg.SetLine(1, Constants.Playlist.NOAUDIOFILESFOUND);
        dlg.DoModal(GUIWindowManager.ActiveWindow);
      }
      else
      {
        MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
        string plsPath = s.GetValueAsString("music", "playlists", string.Empty);

        StreamWriter w = File.CreateText(CombinePathAndFilename(plsPath, plsFilename));
        w.WriteLine("#EXTM3U");

        foreach (string f in lstFiles)
        {
          dlgOp.SetCurrentFile(GetFilename(f));

          w.WriteLine("#EXTINF:0," + RemoveFileExtension(GetFilename(f)));
          w.WriteLine(f);
        }

        w.Close();
      }
    }

    private void CreateAudioPlaylistFromSelectedFiles()
    {
      VirtualKeyboard keyboard = (VirtualKeyboard)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_VIRTUAL_KEYBOARD);
      keyboard.Reset();
      //			keyboard.Text = "New Audio Playlist";
      keyboard.Text = Constants.Playlist.NEWAUDIOPLAYLIST;
      keyboard.DoModal(GUIWindowManager.ActiveWindow);

      if (!keyboard.IsConfirmed) return;

      lstFiles = new List<string>();

      ShowDialogOperation(GUIDialogOperation.DialogType.AUDIO_PLAYLIST_CREATE);
      //			dlgOp.SetText("Reading files . . .");
      dlgOp.SetText(Constants.Dialog.READFILE);

      foreach (Info info in selectedList)
      {
        if (info.IsPath)
        {
          ReadDirectories(info.Path.Path, true, Utils.AudioExtensions);
        }
        else
        {
          foreach (string e in Utils.AudioExtensions)
          {
            if (e.Equals(GetFileExtension(info.File.Name)))
            {
              lstFiles.Add(CombinePathAndFilename(info.File.Path, info.File.Name));
              break;
            }
          }
        }
      }

      dlgOp.Close();

      if (lstFiles.Count == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("Create Audio Playlist");
                        dlg.SetLine(1, "No audio files found!"); */
        dlg.SetHeading(Constants.Dialog.CREATEAUDIO);
        dlg.SetLine(1, Constants.Playlist.NOAUDIOFILESFOUND);
        dlg.DoModal(GUIWindowManager.ActiveWindow);
      }
      else
      {
        MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
        string plsPath = s.GetValueAsString("music", "playlists", string.Empty);

        StreamWriter w = File.CreateText(CombinePathAndFilename(plsPath, keyboard.Text.Trim() + ".m3u"));
        w.WriteLine("#EXTM3U");

        foreach (string f in lstFiles)
        {
          w.WriteLine("#EXTINF:0," + RemoveFileExtension(GetFilename(f)));
          w.WriteLine(f);
        }

        w.Close();
      }
    }

    private void CreateVideoPlaylist()
    {
      VirtualKeyboard keyboard = (VirtualKeyboard)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_VIRTUAL_KEYBOARD);
      keyboard.Reset();
      //			keyboard.Text = "New Video Playlist";
      keyboard.Text = Constants.Playlist.NEWVIDEOPLAYLIST;
      keyboard.DoModal(GUIWindowManager.ActiveWindow);

      if (keyboard.IsConfirmed)
      {
        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

        GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
        dlg.Reset();
        /*				dlg.SetHeading("Create Video Playlist");
                        dlg.SetLine(1, "Would you like to include all video files of");
                        dlg.SetLine(2, "the current folder's subdirectories?"); */
        dlg.SetHeading(Constants.Dialog.CREATEVIDEO);
        dlg.SetLine(1, Constants.Playlist.INCLUDEVIDEOFILES);
        dlg.SetLine(2, Constants.Playlist.CURRENTFOLDERSUBDIR);
        if (item.IsFolder)
        {
          dlg.SetLine(3, "(" + CombinePathAndFilename(currentPath, item.Label) + ")");
        }
        else
        {
          dlg.SetLine(3, "(" + currentPath + ")");
        }
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        ShowDialogOperation(GUIDialogOperation.DialogType.VIDEO_PLAYLIST_CREATE);
        if (dlg.IsConfirmed)
        {
          CreateVideoPlaylist(item.Path, keyboard.Text + ".m3u", true);
        }
        else
        {
          CreateVideoPlaylist(item.Path, keyboard.Text + ".m3u", false);
        }
        dlgOp.Close();
      }
    }

    private void CreateVideoPlaylist(string path, string plsFilename, bool subfolders)
    {
      /*ArrayList*/
      lstFiles = new List<string>();
      //dlgOp.SetCurrentFile("Reading files . . .");
      //			dlgOp.SetText("Reading files . . .");
      dlgOp.SetText(Constants.Dialog.READFILE);
      ReadDirectories(path, subfolders, Utils.VideoExtensions/*, lstFiles*/);

      if (lstFiles.Count == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("Create Video Playlist");
                        dlg.SetLine(1, "No video files found!"); */
        dlg.SetHeading(Constants.Dialog.CREATEVIDEO);
        dlg.SetLine(1, Constants.Playlist.NOVIDEOFILESFOUND);
        dlg.DoModal(GUIWindowManager.ActiveWindow);
      }
      else
      {
        MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
        string plsPath = s.GetValueAsString("movies", "playlists", string.Empty);

        StreamWriter w = File.CreateText(CombinePathAndFilename(plsPath, plsFilename));
        w.WriteLine("#EXTM3U");

        foreach (string f in lstFiles)
        {
          dlgOp.SetCurrentFile(GetFilename(f));
          w.WriteLine("#EXTINF:0," + RemoveFileExtension(GetFilename(f)));
          w.WriteLine(f);
        }

        w.Close();
      }
    }

    private void CreateVideoPlaylistFromSelectedFiles()
    {
      VirtualKeyboard keyboard = (VirtualKeyboard)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_VIRTUAL_KEYBOARD);
      keyboard.Reset();
      //			keyboard.Text = "New Video Playlist";
      keyboard.Text = Constants.Playlist.NEWVIDEOPLAYLIST;
      keyboard.DoModal(GUIWindowManager.ActiveWindow);

      if (!keyboard.IsConfirmed) return;

      lstFiles = new List<string>();

      ShowDialogOperation(GUIDialogOperation.DialogType.VIDEO_PLAYLIST_CREATE);
      //			dlgOp.SetText("Reading files . . .");
      dlgOp.SetText(Constants.Dialog.READFILE);

      foreach (Info info in selectedList)
      {
        if (info.IsPath)
        {
          ReadDirectories(info.Path.Path, true, Utils.VideoExtensions);
        }
        else
        {
          foreach (string e in Utils.VideoExtensions)
          {
            if (e.Equals(GetFileExtension(info.File.Name)))
            {
              lstFiles.Add(CombinePathAndFilename(info.File.Path, info.File.Name));
              break;
            }
          }
        }
      }

      dlgOp.Close();

      if (lstFiles.Count == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("Create Video Playlist");
                        dlg.SetLine(1, "No video files found!"); */
        dlg.SetHeading(Constants.Dialog.CREATEVIDEO);
        dlg.SetLine(1, Constants.Playlist.NOVIDEOFILESFOUND);
        dlg.DoModal(GUIWindowManager.ActiveWindow);
      }
      else
      {
        MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
        string plsPath = s.GetValueAsString("movies", "playlists", string.Empty);

        StreamWriter w = File.CreateText(CombinePathAndFilename(plsPath, keyboard.Text.Trim() + ".m3u"));
        w.WriteLine("#EXTM3U");

        foreach (string f in lstFiles)
        {
          w.WriteLine("#EXTINF:0," + RemoveFileExtension(GetFilename(f)));
          w.WriteLine(f);
        }

        w.Close();
      }
    }
    #endregion

    #region AddPlaylistRoutines
    private void AddToAudioPlaylist()
    {
      MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
      string plsPath = s.GetValueAsString("music", "playlists", string.Empty);
      string[] files = Directory.GetFiles(plsPath, "*.m3u");

      if (files.Length == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("No playlists found");
                        dlg.SetLine(1, "No playlists found in directory"); */
        dlg.SetHeading(Constants.Playlist.NOPLAYLIST);
        dlg.SetLine(1, Constants.Playlist.NOPLAYLISTDIR);
        dlg.SetLine(2, plsPath);
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        return;
      }

      GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      mnu.Reset();
      //			mnu.SetHeading("Select Playlist");
      mnu.SetHeading(Constants.Playlist.SELECTPLAYLIST);

      for (int i = 0; i < files.Length; i++)
      {
        mnu.Add(GetFilename(files[i]));
      }

      mnu.DoModal(winId);

      if ((mnu.SelectedLabel >= 0) && (mnu.SelectedLabel < files.Length))
      {
        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);
        StreamWriter w = File.AppendText(files[mnu.SelectedLabel]);

        if (item.IsFolder)
        {
          lstFiles = new List<string>();
          ShowDialogOperation(GUIDialogOperation.DialogType.AUDIO_PLAYLIST_ADD);
          //dlgOp.Show(winId);
          ReadDirectories(item.Path, true, Utils.AudioExtensions);
          dlgOp.Close();

          if (lstFiles.Count == 0)
          {
            GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
            dlg.Reset();
            /*						dlg.SetHeading("Add to Audio Playlist");
                                    dlg.SetLine(1, "No audio files found!"); */
            dlg.SetHeading(Constants.Dialog.ADDAUDIO);
            dlg.SetLine(1, Constants.Playlist.NOAUDIOFILESFOUND);
            dlg.DoModal(GUIWindowManager.ActiveWindow);
          }
          else
          {
            foreach (string f in lstFiles)
            {
              w.WriteLine("#EXTINF:0," + GetFilename(f));
              w.WriteLine(f);
            }
          }
        }
        else
        {
          w.WriteLine("#EXTINF:0," + item.Label);
          w.WriteLine(CombinePathAndFilename(item.Path, item.Label));
        }

        w.Close();
      }
    }

    private void AddSelectedFilesToAudioPlaylist()
    {
      MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
      string plsPath = s.GetValueAsString("music", "playlists", string.Empty);
      string[] files = Directory.GetFiles(plsPath, "*.m3u");

      if (files.Length == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("No playlists found");
                        dlg.SetLine(1, "No playlists found in directory"); */
        dlg.SetHeading(Constants.Playlist.NOPLAYLIST);
        dlg.SetLine(1, Constants.Playlist.NOPLAYLISTDIR);
        dlg.SetLine(2, plsPath);
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        return;
      }

      GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      mnu.Reset();
      //			mnu.SetHeading("Select Playlist");
      mnu.SetHeading(Constants.Playlist.SELECTPLAYLIST);

      for (int i = 0; i < files.Length; i++)
      {
        mnu.Add(GetFilename(files[i]));
      }

      mnu.DoModal(winId);

      if ((mnu.SelectedLabel >= 0) && (mnu.SelectedLabel < files.Length))
      {
        lstFiles = new List<string>();

        ShowDialogOperation(GUIDialogOperation.DialogType.AUDIO_PLAYLIST_ADD);
        //				dlgOp.SetText("Reading files . . .");
        dlgOp.SetText(Constants.Dialog.READFILE);

        foreach (Info info in selectedList)
        {
          if (info.IsPath)
          {
            ReadDirectories(info.Path.Path, true, Utils.AudioExtensions);
          }
          else
          {
            foreach (string e in Utils.AudioExtensions)
            {
              if (e.Equals(GetFileExtension(info.File.Name)))
              {
                lstFiles.Add(CombinePathAndFilename(info.File.Path, info.File.Name));
                break;
              }
            }
          }
        }

        dlgOp.Close();

        if (lstFiles.Count == 0)
        {
          GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
          dlg.Reset();
          /*					dlg.SetHeading("Create Audio Playlist");
                              dlg.SetLine(1, "No audio files found!"); */
          dlg.SetHeading(Constants.Dialog.CREATEAUDIO);
          dlg.SetLine(1, Constants.Playlist.NOAUDIOFILESFOUND);
          dlg.DoModal(GUIWindowManager.ActiveWindow);
        }
        else
        {
          StreamWriter w = File.AppendText(files[mnu.SelectedLabel]);

          foreach (string f in lstFiles)
          {
            w.WriteLine("#EXTINF:0," + RemoveFileExtension(GetFilename(f)));
            w.WriteLine(f);
          }

          w.Close();
        }
      }
    }

    private void AddToVideoPlaylist()
    {
      MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
      string plsPath = s.GetValueAsString("movies", "playlists", string.Empty);
      string[] files = Directory.GetFiles(plsPath, "*.m3u");

      if (files.Length == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("No playlists found");
                        dlg.SetLine(1, "No playlists found in directory"); */
        dlg.SetHeading(Constants.Playlist.NOPLAYLIST);
        dlg.SetLine(1, Constants.Playlist.NOPLAYLISTDIR);
        dlg.SetLine(2, plsPath);
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        return;
      }

      GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      mnu.Reset();
      //			mnu.SetHeading("Select Playlist");
      mnu.SetHeading(Constants.Playlist.SELECTPLAYLIST);

      for (int i = 0; i < files.Length; i++)
      {
        mnu.Add(GetFilename(files[i]));
      }

      mnu.DoModal(winId);

      if ((mnu.SelectedLabel >= 0) && (mnu.SelectedLabel < files.Length))
      {
        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);
        StreamWriter w = File.AppendText(files[mnu.SelectedLabel]);

        if (item.IsFolder)
        {
          lstFiles = new List<string>();
          ShowDialogOperation(GUIDialogOperation.DialogType.AUDIO_PLAYLIST_ADD);
          //dlgOp.Show(winId);
          ReadDirectories(item.Path, true, Utils.AudioExtensions);
          dlgOp.Close();

          if (lstFiles.Count == 0)
          {
            GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
            dlg.Reset();
            /*						dlg.SetHeading("Add to Video Playlist");
                                    dlg.SetLine(1, "No video files found!"); */
            dlg.SetHeading(Constants.Dialog.ADDVIDEO);
            dlg.SetLine(1, Constants.Playlist.NOVIDEOFILESFOUND);
            dlg.DoModal(GUIWindowManager.ActiveWindow);
          }
          else
          {
            foreach (string f in lstFiles)
            {
              w.WriteLine("#EXTINF:0," + GetFilename(f));
              w.WriteLine(f);
            }
          }
        }
        else
        {
          w.WriteLine("#EXTINF:0," + item.Label);
          w.WriteLine(CombinePathAndFilename(item.Path, item.Label));
        }

        w.Close();
      }
    }

    private void AddSelectedFilesToVideoPlaylist()
    {
      MediaPortal.Profile.Settings s = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml"));
      string plsPath = s.GetValueAsString("movies", "playlists", string.Empty);
      string[] files = Directory.GetFiles(plsPath, "*.m3u");

      if (files.Length == 0)
      {
        GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
        dlg.Reset();
        /*				dlg.SetHeading("No playlists found");
                        dlg.SetLine(1, "No playlists found in directory"); */
        dlg.SetHeading(Constants.Playlist.NOPLAYLIST);
        dlg.SetLine(1, Constants.Playlist.NOPLAYLISTDIR);
        dlg.SetLine(2, plsPath);
        dlg.DoModal(GUIWindowManager.ActiveWindow);

        return;
      }

      GUIDialogMenu mnu = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);
      mnu.Reset();
      //			mnu.SetHeading("Select Playlist");
      mnu.SetHeading(Constants.Playlist.SELECTPLAYLIST);

      for (int i = 0; i < files.Length; i++)
      {
        mnu.Add(GetFilename(files[i]));
      }

      mnu.DoModal(winId);

      if ((mnu.SelectedLabel >= 0) && (mnu.SelectedLabel < files.Length))
      {
        lstFiles = new List<string>();

        ShowDialogOperation(GUIDialogOperation.DialogType.AUDIO_PLAYLIST_ADD);
        //				dlgOp.SetText("Reading files . . .");
        dlgOp.SetText(Constants.Dialog.READFILE);

        foreach (Info info in selectedList)
        {
          if (info.IsPath)
          {
            ReadDirectories(info.Path.Path, true, Utils.VideoExtensions);
          }
          else
          {
            foreach (string e in Utils.VideoExtensions)
            {
              if (e.Equals(GetFileExtension(info.File.Name)))
              {
                lstFiles.Add(CombinePathAndFilename(info.File.Path, info.File.Name));
                break;
              }
            }
          }
        }

        dlgOp.Close();

        if (lstFiles.Count == 0)
        {
          GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
          dlg.Reset();
          /*					dlg.SetHeading("Create Video Playlist");
                              dlg.SetLine(1, "No video files found!"); */
          dlg.SetHeading(Constants.Dialog.CREATEVIDEO);
          dlg.SetLine(1, Constants.Playlist.NOVIDEOFILESFOUND);
          dlg.DoModal(GUIWindowManager.ActiveWindow);
        }
        else
        {
          StreamWriter w = File.AppendText(files[mnu.SelectedLabel]);

          foreach (string f in lstFiles)
          {
            w.WriteLine("#EXTINF:0," + RemoveFileExtension(GetFilename(f)));
            w.WriteLine(f);
          }

          w.Close();
        }
      }
    }
    #endregion

    #region EmptyRecycleBin
    private void EmptyRecycleBin()
    {
      GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
      dlg.Reset();
      dlg.SetDefaultToYes(true);

      //					dlg.SetHeading("Confirm");
      dlg.SetHeading(Constants.Dialog.CONFIRM);
      //					dlg.SetLine(1, "Empty Recycle Bin" + "?");
      dlg.SetLine(1, Constants.Dialog.EMPTYRECYCLEBIN + "?");
      dlg.DoModal(GUIWindowManager.ActiveWindow);

      if (dlg.IsConfirmed)
      {
        try
        {
          uint result = SHEmptyRecycleBin(IntPtr.Zero, null, RecycleFlags.SHERB_NOCONFIRMATION | RecycleFlags.SHERB_NOPROGRESSUI);
        }
        catch (Exception ex)
        {
          Log.Error("File Explorer: Unable to clear Recycle Bin: " + ex.Message);

          GUIDialogOK dlgOK = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
          dlgOK.Reset();
          //									dlg.SetHeading("Error");
          //									dlg.SetLine(2, "Unable to empty Recycle Bin + "!");
          dlgOK.SetHeading(Constants.Operation.ERROR);
          dlgOK.SetLine(1, Constants.Operation.UNABLETOEMPTYRECYCLEBIN + "!");
          dlgOK.DoModal(GUIWindowManager.ActiveWindow);
        }
      }
    }
    #endregion

    #region Picture display
    private void OnShowPicture(string strFile)
    {
      GUISlideShow SlideShow = (GUISlideShow)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_SLIDESHOW);
      if (SlideShow == null)
      {
        return;
      }

      SlideShow.Reset();
      SlideShow.Add(strFile);
      /*
      for (int i = 0; i < GetItemCount(); ++i)
      {
        GUIListItem item = GetItem(i);
        if (!item.IsFolder)
        {
          if (item.IsRemote)
          {
            continue;
          }
          SlideShow.Add(item.Path);
        }
      }
      */
      if (SlideShow.Count > 0)
      {
        GUIWindowManager.ActivateWindow((int)GUIWindow.Window.WINDOW_SLIDESHOW);
        SlideShow.Select(strFile);
      }
    }
    #endregion

    private void AddToMPTVSeries()
    {

        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);
        if (item.IsFolder)
        {
            DBImportPath[] pathes = DBImportPath.GetAll();

            if (pathes.Select(p => p[DBImportPath.cPath].ToString().ToLowerInvariant()).Contains(item.Path.ToLowerInvariant()))
            {
                GUIDialogNotify dlg = (GUIDialogNotify)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_NOTIFY);
                if (dlg == null) return;
                dlg.SetHeading(Constants.View.WARNING);
                dlg.SetText(Constants.View.IMPORTPATHALREADYEXIST);
                dlg.DoModal(GUIWindowManager.ActiveWindow);
            }
            else 
            {
                DeviceManager.StopMonitor();
                DBImportPath path = new DBImportPath();
                path[DBImportPath.cEnabled] = "1";
                path[DBImportPath.cIndex] = pathes.Length;
                path[DBImportPath.cPath] = item.Path;
                path.Commit();
                GUIDialogNotify dialog = (GUIDialogNotify)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_NOTIFY);
                if (dialog == null) return;
                dialog.SetHeading(Constants.View.SUCCESS);
                dialog.SetText(Constants.View.IMPORTPATHADDED);
                dialog.DoModal(GUIWindowManager.ActiveWindow);
                DeviceManager.StartMonitor();
            }
        }
    }

    private void AddToMovPics()
    {

        GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);
        if (item.IsFolder)
        {

            List<MediaPortal.Plugins.MovingPictures.Database.DBImportPath> pathes = MediaPortal.Plugins.MovingPictures.Database.DBImportPath.GetAllUserDefined();

            if (pathes.Select(p => p.FullPath.ToLowerInvariant()).Contains(item.Path.ToLowerInvariant()))
            {
                GUIDialogNotify dlg = (GUIDialogNotify)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_NOTIFY);
                if (dlg == null) return;
                dlg.SetHeading(Constants.View.WARNING);
                dlg.SetText(Constants.View.IMPORTPATHALREADYEXIST);
                dlg.DoModal(GUIWindowManager.ActiveWindow);
            }
            else
            {
                MovingPicturesCore.Importer.Stop();
                MediaPortal.Plugins.MovingPictures.Database.DBImportPath path = MediaPortal.Plugins.MovingPictures.Database.DBImportPath.Get(item.Path);
                path.Commit();
                GUIDialogNotify dialog = (GUIDialogNotify)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_NOTIFY);
                if (dialog == null) return;
                dialog.SetHeading(Constants.View.SUCCESS);
                dialog.SetText(Constants.View.IMPORTPATHADDED);
                dialog.DoModal(GUIWindowManager.ActiveWindow);
                MovingPicturesCore.Importer.RestartScanner();
            }
        }
    }
    #endregion

    #region Events
    public void OnClick()
    {
      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      if (selectionMode)
      {
        if (item.IsRemote)
        {
          item.IsRemote = false;

          int i = 0;
          foreach (Info info in selectedList)
          {
            if (info.IsPath)
            {
              if (info.Path.Name.Equals(item.Label))
              {
                break;
              }
            }
            else
            {
              if (info.File.Name.Equals(item.Label))
              {
                break;
              }
            }

            i++;
          }

          selectedList.RemoveAt(i);
          if (selectedList.Count == 0) selectedList = null;
        }
        else
        {
          if (item.Label.Equals(".."))
          {
            SelectionMode = false;
            return;
          }
          if (item.MusicTag == null)
            return;

          item.IsRemote = true;

          if (selectedList == null) selectedList = new List<Info>();

          selectedList.Add((Info)item.MusicTag);

          /*
          foreach (Info info in currentPathList)
          {
              if ((info.IsPath) && (item.IsFolder))
              {
                  if (info.Path.Name.Trim().Equals(item.Label.Trim()))
                  {
                      selectedList.Add(info);
                      return;
                  }
              }
              else if ((info.IsFile) && (!item.IsFolder))
              {
                  if (info.File.Name.Trim().Equals(item.Label.Trim()))
                  {
                      selectedList.Add(info);
                      return;
                  }
              }
          }
          */
        }

        return;
      }

      if (item.Label.Trim().Equals(".."))
      {
        currentPath = item.Path; //this.GetPath(currentPath);
        LoadPath();
        FillListControl();

        return;
      }

      if (item.IsFolder)
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsPath)
          {
            if (info.Path.Name.Trim().Equals(item.Label.Trim()))
            {
              string temp = currentPath;

              currentPath = info.Path.Path;
              if (!LoadPath())
              {
                currentPath = temp;
                Update();
                return;
              }
              FillListControl();

              return;
            }
          }
        }
      }
      else
      {
        foreach (Info info in currentPathList)
        {
          if (info.IsFile)
          {
            if (info.File.Name.Trim().Equals(item.Label.Trim()))
            {
              string ext = GetFileExtension(info.File.Name);
              ext = ext.ToLower().Trim();

              foreach (string e in Utils.PictureExtensions)
              {
                if (e.ToLower().Trim().Equals(ext))
                {
                  //MediaPortal.Player.g_Player.Play(info.File.Path + "\\" + info.File.Name);
                  //MediaPortal.Player.g_Player.Play(CombinePathAndFilename(info.File.Path, info.File.Name));
                  //MediaPortal.Player.g_Player.ShowFullScreenWindow();
                  OnShowPicture(CombinePathAndFilename(info.File.Path, info.File.Name));
                  //GUIWindowManager.ActivateWindow((int)GUIWindow.Window.WINDOW_FULLSCREEN_VIDEO);
                  return;
                }
              }

              foreach (string e in Utils.VideoExtensions)
              {
                if (e.ToLower().Trim().Equals(ext))
                {
                  // Play video file
                  //MediaPortal.Player.g_Player.Play(info.File.Path + "\\" + info.File.Name);
                  MediaPortal.Player.g_Player.Play(CombinePathAndFilename(info.File.Path, info.File.Name));
                  MediaPortal.Player.g_Player.ShowFullScreenWindow();
                  //GUIWindowManager.ActivateWindow((int)GUIWindow.Window.WINDOW_FULLSCREEN_VIDEO);
                  return;
                }
              }

              // This is routine is used, if the intgrated MusicPreview does not
              // support audiofiletype.
              foreach (string e in Utils.AudioExtensions)
              {
                if (e.ToLower().Trim().Equals(ext))
                {
                  // Play audio file
                  //MediaPortal.Player.g_Player.Play(info.File.Path + "\\" + info.File.Name);
                  MediaPortal.Player.g_Player.Play(CombinePathAndFilename(info.File.Path, info.File.Name));

                  return;
                }
              }

              foreach (string e in Constants.ViewerExtensions.TextPreviewExtensions)
              {
                if (e.Equals(ext))
                {
                  TextPreview txt = (TextPreview)GUIWindowManager.GetWindow(Constants.WindowIDs.TEXTVIEWER);
                  if (!txt.LoadTextFile(CombinePathAndFilename(info.File.Path, info.File.Name)))
                  {
                    return;
                  }

                  txt.DoModal(winId);
                  return;
                }
              }

              GUIDialogYesNo dlg = (GUIDialogYesNo)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
              dlg.Reset();
              dlg.SetDefaultToYes(true);
              //							dlg.SetHeading("File Preview");
              dlg.SetHeading(Constants.View.FILEPREVIEW);
              //							dlg.SetLine(1, "There was no Preview PlugIn found for");
              dlg.SetLine(1, Constants.View.NOPREVIEW);
              dlg.SetLine(2, "\"" + info.File.Name + "\".");
              //							dlg.SetLine(3, "Should it be opend using the Text Preview?");
              dlg.SetLine(3, Constants.View.OPENTEXT);
              dlg.DoModal(GUIWindowManager.ActiveWindow);

              if (dlg.IsConfirmed)
              {
                TextPreview txt = (TextPreview)GUIWindowManager.GetWindow(Constants.WindowIDs.TEXTVIEWER);
                txt.LoadTextFile(CombinePathAndFilename(info.File.Path, info.File.Name));
                txt.DoModal(winId);
              }

              return;
            }
          }
        }
      }
    }

    public void OnSelectionChanged()
    {
      string s = string.Empty;

      GUIListItem item = GUIControl.GetSelectedListItem(winId, lstId);

      foreach (Info info in currentPathList)
      {
        if (info.IsFile)
        {
          if (info.File.Name.Trim().Equals(item.Label.Trim()))
          {
            //						s = " Attributes:";
            s = Constants.View.ATTRIBUTES;
            if (info.File.Hidden)
            {
              //							s +=" Hidden;";
              s += Constants.View.HIDDEN;
            }
            if (info.File.ReadOnly)
            {
              //							s += " ReadOnly;";
              s += Constants.View.READONLY;
            }
            if (info.File.SystemFile)
            {
              //							s += " Systemfile;";
              s += Constants.View.SYSTEMFILE;
            }
            if (info.File.Compressed)
            {
              //							s += " Compressed;";
              s += Constants.View.COMPRESSED;
            }
            if (info.File.Encrypted)
            {
              //							s += " Encrypted;";
              s += Constants.View.ENCRYPTED;
            }

            //						if (s.Equals(" Attributes:"))
            if (s.Equals(Constants.View.ATTRIBUTES))
            {
              //							s += " None";
              s += Constants.View.NONE;
            }

            /*						s += "\n Created on: " + info.File.CreatedOn;
                                    s += "\n Last accessed: " + info.File.LastRead;
                                    s += "\n Last written: " + info.File.LastChanged; */
            s += "\n" + Constants.View.CREATED + info.File.CreatedOn;
            s += "\n" + Constants.View.ACCESSED + info.File.LastRead;
            s += "\n" + Constants.View.WRITTEN + info.File.LastChanged;

            GUIControl.SetControlLabel(winId, lblId, s);
            return;
          }
        }
        else
        {
          if (info.IsPath)
          {
            if (info.Path.Name.Trim().Equals(item.Label.Trim()))
            {
              //Log.Info(info.Path.Name.Trim());
              //							s = " Attributes:";
              s = Constants.View.ATTRIBUTES;
              if (info.Path.Hidden)
              {
                //							    s +=" Hidden;";
                s += Constants.View.HIDDEN;
              }
              if (info.Path.ReadOnly)
              {
                //								s += " ReadOnly;";
                s += Constants.View.READONLY;
              }
              if (info.Path.SystemFile)
              {
                //								s += " Systemdirectory;";
                s += Constants.View.SYSTEMDIR;
              }
              if (info.Path.Compressed)
              {
                //								s += " Compressed;";
                s += Constants.View.COMPRESSED;
              }
              if (info.Path.Encrypted)
              {
                //								s += " Encrypted;";
                s += Constants.View.ENCRYPTED;
              }

              //							if (s.Equals(" Attributes:"))
              if (s.Equals(Constants.View.ATTRIBUTES))
              {
                //								s += " None";
                s += Constants.View.NONE;
              }

              /*							s += "\n Created on: " + info.Path.CreatedOn;
                                          s += "\n Last accessed: " + info.Path.LastRead;
                                          s += "\n Last written: " + info.Path.LastChanged; */
              s += "\n" + Constants.View.CREATED + info.Path.CreatedOn;
              s += "\n" + Constants.View.ACCESSED + info.Path.LastRead;
              s += "\n" + Constants.View.WRITTEN + info.Path.LastChanged;

              GUIControl.SetControlLabel(winId, lblId, s);
              return;
            }
          }
        }
      }

      GUIControl.SetControlLabel(winId, lblId, s);
    }
    #endregion

    #region Utils

    private bool IsMPTVSeriesEnabled()
    {
        Assembly[] all = AppDomain.CurrentDomain.GetAssemblies();
        try
        {
            if (all.Where(e => e.GetName().Name == "MP-TVSeries").Count() > 0)
            {
                return true;
            }
        }
        catch
        {
            return false;
        }
        return false;
    }
    private bool IsMovPicsEnabled()
    {
        Assembly[] all = AppDomain.CurrentDomain.GetAssemblies();
        try
        {
            if (all.Where(e => e.GetName().Name == "Moving Pictures").Count() > 0)
            {
                return true;
            }
        }
        catch
        {
            return false;
        }
        return false;
    }
    private string SanitizePath(string path)
    {
      if ((path.EndsWith("\\")) || (path.EndsWith("/")))
      {
        return path.Substring(0, path.Length - 1);
      }
      else
      {
        return path;
      }
    }

    private void SetFileExplorerProperty(string propertyName, string propertyValue)
    {
      if (string.IsNullOrEmpty(propertyValue))
        propertyValue = " ";

      if (lstId == Constants.ControlIDs.LISTBOX_LEFT)
        GUIPropertyManager.SetProperty("#FileExplorer.Left." + propertyName, propertyValue);
      else if (lstId == Constants.ControlIDs.LISTBOX_RIGHT)
        GUIPropertyManager.SetProperty("#FileExplorer.Right." + propertyName, propertyValue);
      else
      {
        GUIPropertyManager.SetProperty("#FileExplorer.Left." + propertyName, " ");
        GUIPropertyManager.SetProperty("#FileExplorer.Right." + propertyName, " ");
      }
    }
  
    private string UppercaseFirst(string s)
    {
      // Check for empty string.
      if (string.IsNullOrEmpty(s))
      {
        return string.Empty;
      }
      // Return char and concat substring.
      return char.ToUpper(s[0]) + s.Substring(1);
    }

    private string LowercaseFirst(string s)
    {
      // Check for empty string.
      if (string.IsNullOrEmpty(s))
      {
        return string.Empty;
      }
      // Return char and concat substring.
      return char.ToLower(s[0]) + s.Substring(1);
    }

    private bool IsSystemAttribute(FileAttributes a)
    {
      return ((FileAttributes.System & a) == FileAttributes.System);
    }

    private bool IsReadOnlyAttribute(FileAttributes a)
    {
      return ((FileAttributes.ReadOnly & a) == FileAttributes.ReadOnly);
    }

    private bool IsHiddenAttribute(FileAttributes a)
    {
      return ((FileAttributes.Hidden & a) == FileAttributes.Hidden);
    }

    private bool IsCompressedAttribute(FileAttributes a)
    {
      return ((FileAttributes.Compressed & a) == FileAttributes.Compressed);
    }

    private bool IsEncryptedAttribute(FileAttributes a)
    {
      return ((FileAttributes.Encrypted & a) == FileAttributes.Encrypted);
    }

    private FileAttributes CreateFileAtributes(bool hidden, bool compressed, bool systemfile, bool readOnly)
    {
      FileAttributes a = new FileAttributes();

      if ((!hidden) && (!compressed) && (!systemfile) && (!readOnly))
      {
        a = a | FileAttributes.Normal;
        return a;
      }

      if (hidden)
      {
        a = a | FileAttributes.Hidden;
      }

      if (compressed)
      {
        a = a | FileAttributes.Compressed;
      }

      if (systemfile)
      {
        a = a | FileAttributes.System;
      }

      if (readOnly)
      {
        a = a | FileAttributes.ReadOnly;
      }

      return a;
    }

    private System.UInt32 CreateFileAtributes2(bool hidden, bool systemfile, bool readOnly)
    {
      System.UInt32 a = 0;

      if ((!hidden) && (!systemfile) && (!readOnly))
      {
        a = DrivesView.FILE_ATTRIBUTE_NORMAL;
        return a;
      }

      if (hidden)
      {
        a = DrivesView.FILE_ATTRIBUTE_HIDDEN;
      }

      if (systemfile)
      {
        a |= DrivesView.FILE_ATTRIBUTE_SYSTEM;
      }

      if (readOnly)
      {
        a |= DrivesView.FILE_ATTRIBUTE_READONLY;
      }

      return a;
    }

    private string GetFilename(string filePath)
    {
      int index = filePath.LastIndexOf("\\");

      if (index == -1)
      {
        index = filePath.LastIndexOf("/");
      }

      if (index == -1)
      {
        return filePath;
      }

      return filePath.Substring(index + 1);
    }

    private string GetPath(string filePath)
    {
      filePath = SanitizePath(filePath);

      int index = filePath.LastIndexOf("\\");

      if (index == -1)
      {
        index = filePath.LastIndexOf("/");
      }

      if (index == -1)
      {
        return filePath;
      }

      string path = filePath.Substring(0, index);
      if (path.EndsWith(":"))
      {
        path = path + "\\";
      }

      return path;
    }

    private string GetFileExtension(string filename)
    {
      int index = filename.LastIndexOf(".");

      if (index == -1)
      {
        return String.Empty;
      }

      return filename.Substring(index);
    }

    private string RemoveFileExtension(string filename)
    {
      int index = filename.LastIndexOf(".");

      if (index == -1)
      {
        return filename;
      }

      return filename.Substring(0, index);
    }

    private void ReadDirectories(string path, bool subfolders, ArrayList extensions/*, ArrayList lstFiles*/)
    {
      string filter = string.Empty;
      foreach (string s in extensions)
      {
        if (!s.StartsWith("*"))
        {
          if (!s.StartsWith("."))
          {
            //filter += "*." + s + ",";
            filter = "*." + s;
          }
          else
          {
            //filter += "*" + s + ",";
            filter = "*" + s;
          }
        }
        else
        {
          //filter += s + ",";
          filter = s;
        }

        ReadDirectories2(path, subfolders, filter/*, lstFiles*/);
      }

      //filter = filter.Substring(0, filter.Length - 1);
      //ReadDirectories(path, subfolders, filter, ref lstFiles);
    }

    private void ReadDirectories2(string path, bool subfolders, string filter/*, ArrayList lstFiles*/)
    {
      if (subfolders)
      {
        //string[] files = System.IO.Directory.GetFileSystemEntries(path, filter);
        string[] files = null;
        try
        {
          files = Directory.GetFileSystemEntries(path);
        }
        catch
        {
        }

        if (files != null)
          foreach (string s in files)
          {
            if (File.Exists(s))
            {
              string temp = "*" + GetFileExtension(GetFilename(s));

              if (temp.Equals(filter))
              {
                lstFiles.Add(s);
              }
            }
            else
            {
              ReadDirectories2(s, subfolders, filter/*, lstFiles*/);
            }
          }
      }
      else
      {
        string[] files = null;
        try
        {
          files = Directory.GetFiles(path, filter);
        }
        catch
        {
        }

        if (files != null)
          foreach (string s in files)
          {
            lstFiles.Add(s);
          }
      }
    }

    private void ShowDialogOperation(GUIDialogOperation.DialogType type)
    {
      dlgOp = (GUIDialogOperation)GUIWindowManager.GetWindow(Constants.WindowIDs.DIALOGOPERATION);

      if (dlgOp == null)
      {
        return;
      }
      dlgOp.Reset();
      dlgOp.Type = type;
      dlgOp.Show(winId);
    }

    private string CombinePathAndFilename(string path, string filename)
    {
      if ((path.EndsWith("\\")) || (path.EndsWith("/")))
      {
        return path + filename;
      }
      else
      {
        return path + "\\" + filename;
      }
    }
    #endregion

    #region Properties
    public string Path
    {
      get { return currentPath; }
      set
      {
        currentPath = value;
        currentDrive = currentPath.Substring(0, 3);
        LoadPath();
        FillListControl();
      }
    }

    public string Drive
    {
      get { return currentDrive; }
    }

    public bool ShowExtensions
    {
      get { return showExtensions; }
      set { showExtensions = value; }
    }

    public bool DeleteFilesToTrashcan
    {
      get { return trashcan; }
      set { trashcan = value; }
    }

    public bool ShowAllFiles
    {
      get { return showAllFiles; }
      set { showAllFiles = value; }
    }

    public bool ShowSystemFiles
    {
      get { return showSystemFiles; }
      set { showSystemFiles = value; }
    }

    public bool ShowSystemDirs
    {
      get { return showSystemDirs; }
      set { showSystemDirs = value; }
    }

    public DrivesView SecondView
    {
      get { return secondView; }
      set { secondView = value; }
    }

    public bool SelectionMode
    {
      get { return selectionMode; }
      set
      {
        selectionMode = value;
        SetFileExplorerProperty("SelectionMode", value.ToString());
      }
    }
    #endregion
  }
}
