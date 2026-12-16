/* Constants.cs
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

namespace FileExplorer
{
  #region enum
  /// <summary>
  /// Enumerations of all Localized Messages
  /// </summary>
  public enum LocalizedMessages
  {
    //here begin PlugInInfo region
    PluginName = 0,
    SetupFormName = 1,
    Description = 2,
    //here begin SetupForm region
    valueName1 = 3,
    valueName2 = 4,
    valueName3 = 5,
    valueName4 = 6,
    valueName5 = 7,
    valueDescription1 = 8,
    valueDescription2 = 9,
    valueDescription3 = 10,
    valueDescription4 = 11,
    valueDescription5 = 12,
    Apply = 13,
    Cancel = 14,
    //here begin Exception region
    Exception = 15,
    Unknown = 16,
    Denied = 17,
    Compress1 = 18,
    Compress2 = 19,
    Cantread1 = 20,
    Cantread2 = 21,
    //here begin Dialog region
    CreateAudio = 22,
    AddFile = 23,
    Path = 24,
    Compress = 25,
    CompressFile = 26,
    Copy = 27,
    File = 28,
    To = 29,
    Decrypt = 30,
    Delete = 31,
    Encrypt = 32,
    Hide = 33,
    Move = 34,
    SetReadOnly = 35,
    RemoveReadOnly = 36,
    Uncompress = 37,
    Unhide = 38,
    CreateVideo = 39,
    AddAudio = 40,
    ReadFile = 41,
    AddVideo = 42,
    //here begin Skin region
    MenuLeft = 43,
    MenuRight = 44,
    //here begin View region
    Folder = 45,
    CD = 46,
    HDD = 47,
    RamDisk = 48,
    Network = 49,
    Removeable = 50,
    Menu = 51,
    SelectDrive = 52,
    Rename = 53,
    CreateDir = 54,
    Encrypt2 = 55,
    Compress3 = 56,
    HideUnhide = 57,
    AddReadOnly = 58,
    CreateAudioDir = 59,
    CreateVideoDir = 60,
    CreateAudioSel = 61,
    CreateVideoSel = 62,
    AddAudioSel = 63,
    AddVideoSel = 64,
    SelectAll = 65,
    DisableSel = 66,
    DisableSelMode = 67,
    EnableSelMode = 68,
    FilePreview = 69,
    NoPreview = 70,
    OpenText = 71,
    Attributes = 72,
    Hidden = 73,
    ReadOnly = 74,
    SystemFile = 75,
    Compressed = 76,
    Encrypted = 77,
    None = 78,
    Created = 79,
    Accessed = 80,
    Written = 81,
    SystemDir = 82,
    //here begin Operation region
    CopyFile = 83,
    From = 84,
    CopyDir = 85,
    CopyingFile = 86,
    TheFile = 87,
    AlreadyExist = 88,
    Overwrite = 89,
    MoveFile = 90,
    MoveDir = 91,
    MovingFile = 92,
    MovingDir = 93,
    TheDir = 94,
    DeleteDir = 95,
    WantDelete = 96,
    AfterDelete = 97,
    DeleteFile = 98,
    Error = 99,
    CantRenameDir = 100,
    CantRenameFile = 101,
    NewFolder = 102,
    CantCreateDir = 103,
    EncryptDecrypt = 104,
    ChangeEncrypt = 105,
    AllSubdir = 106,
    CurrentFolder = 107,
    ChangeCompress = 108,
    HideUnhideSelect = 109,
    HideSelect = 110,
    UnhideSelect = 111,
    ChangeHide = 112,
    SetRemoveFlags = 113,
    SetFlags = 114,
    RemoveFlags = 115,
    SetRemoveFlag = 116,
    ChangeFlag = 117,
    //here begin Playlist region
    NewAudioPlaylist = 118,
    IncludeAudioFiles = 119,
    CurrentFolderSubdir = 120,
    NoAudioFilesFound = 121,
    NewVideoPlaylist = 122,
    IncludeVideoFiles = 123,
    NoVideoFilesFound = 124,
    NoPlaylist = 125,
    NoPlaylistDir = 126,
    SelectPlaylist = 127,
    DefaultFolderLeft = 128,
    DefaultFolderRight = 129,
    Browse = 130,
    EmptyRecycleBin = 131,
    Confirm = 132,
    UnableToEmptyRecycleBin = 133,
    BrowseNetwork = 134,
    TVSImportPath = 135,
    MOVPICSImportPath = 136,
    ImportPathAlreadyExist = 137,
    ImportPathAdded = 138,
    SelectShare = 139,
    Name = 140,
    Warning = 141,
    Success = 142

  }
  #endregion

  /// <summary>
  /// Description of Constants.
  /// </summary>
  public static class Constants
  {
    #region PlugIn Info constants
    public struct PlugInInfo
    {
      /// <summary>
      /// Name of PlugIn.
      /// </summary>
      //			public static readonly string NAME = "File Explorer";
      public static readonly string NAME = LocalizeStrings.Get((int)LocalizedMessages.PluginName);

      /// <summary>
      /// Description of PlugIn.
      /// </summary>
      //			public static readonly string DESCRIPTION = "File Explorer";
      public static readonly string DESCRIPTION = LocalizeStrings.Get((int)LocalizedMessages.Description);

      public static readonly string SETUPFORMNAME = LocalizeStrings.Get((int)LocalizedMessages.SetupFormName);

      /// <summary>
      /// Author of PlugIn.
      /// </summary>
      public static readonly string AUTHOR = "Andreas Groß, framug, SilentException, -ltb- (gfx)";
    }
    #endregion

    #region Window IDs
    public struct WindowIDs
    {
      /// <summary>
      /// The main windows id.
      /// </summary>
      public static readonly int MAIN = 557311;
      public static readonly int TEXTVIEWER = 557312;
      public static readonly int MUSICVIEWER = 557313;
      public static readonly int STREAMINGVIEWER = 557314;
      public static readonly int PICTUREVIEWER = 557315;
      public static readonly int DIALOGOPERATION = 557316;
    }
    #endregion

    #region ControlIDs
    public struct ControlIDs
    {
      public static readonly int LISTBOX_LEFT = 3;
      public static readonly int LISTBOX_RIGHT = 4;
    }
    #endregion

    #region SetupForm
    public struct SetupForm
    {
      public static readonly string[] valueNames = 
//				{"Extensions", "Trashbin", "AllFiles", "SystemFiles", "SystemDirs"};
				{
                 LocalizeStrings.Get((int)LocalizedMessages.valueName1), LocalizeStrings.Get((int)LocalizedMessages.valueName2),
                 LocalizeStrings.Get((int)LocalizedMessages.valueName3), LocalizeStrings.Get((int)LocalizedMessages.valueName4),
                 LocalizeStrings.Get((int)LocalizedMessages.valueName5)
                };

      public static readonly string[] valueDescriptions =
//				{"Show file extensions", "Copy files to trashcan instead of deleting them",
//				 "Show all files", "Show system files", "Show system directories" };
				{
                 LocalizeStrings.Get((int)LocalizedMessages.valueDescription1), LocalizeStrings.Get((int)LocalizedMessages.valueDescription2),
                 LocalizeStrings.Get((int)LocalizedMessages.valueDescription3), LocalizeStrings.Get((int)LocalizedMessages.valueDescription4),
                 LocalizeStrings.Get((int)LocalizedMessages.valueDescription5)
               };

      public static readonly string DEFAULTFOLDERLEFT = LocalizeStrings.Get((int)LocalizedMessages.DefaultFolderLeft);
      public static readonly string DEFAULTFOLDERRIGHT = LocalizeStrings.Get((int)LocalizedMessages.DefaultFolderRight);
      public static readonly string BROWSE = LocalizeStrings.Get((int)LocalizedMessages.Browse);

      public static readonly string APPLY = LocalizeStrings.Get((int)LocalizedMessages.Apply);
      public static readonly string CANCEL = LocalizeStrings.Get((int)LocalizedMessages.Cancel);

      public static readonly bool[] valueStandards = { true, true, false, false, false };

    }
    #endregion

    #region DriveTypes
    public struct DriveTypes
    {
      public static readonly int REMOVEABLE = 2;
      public static readonly int FIXED = 3;
      public static readonly int REMOTEDISK = 4;
      public static readonly int CD_DVD = 5;
      public static readonly int RAMDISK = 6;
    }
    #endregion

    #region ViewerExtensions
    public struct ViewerExtensions
    {
      public static readonly string[] TextPreviewExtensions = { ".txt", ".ini", ".inf", ".bat", ".cs", ".cpp", ".xml", ".h", ".hpp", ".bas", ".vb", ".asm" };
    }
    #endregion

    #region Exceptions
    public struct Exceptions
    {
      public static readonly string EXCEPTION = LocalizeStrings.Get((int)LocalizedMessages.Exception);
      public static readonly string UNKNOWN = LocalizeStrings.Get((int)LocalizedMessages.Unknown);
      public static readonly string DENIED = LocalizeStrings.Get((int)LocalizedMessages.Denied);
      public static readonly string COMPRESS1 = LocalizeStrings.Get((int)LocalizedMessages.Compress1);
      public static readonly string COMPRESS2 = LocalizeStrings.Get((int)LocalizedMessages.Compress2);
      public static readonly string CANTREAD1 = LocalizeStrings.Get((int)LocalizedMessages.Cantread1);
      public static readonly string CANTREAD2 = LocalizeStrings.Get((int)LocalizedMessages.Cantread2);
    }
    #endregion

    #region Dialog
    public struct Dialog
    {
      public static readonly string CREATEAUDIO = LocalizeStrings.Get((int)LocalizedMessages.CreateAudio);
      public static readonly string ADDFILE = LocalizeStrings.Get((int)LocalizedMessages.AddFile);
      public static readonly string PATH = LocalizeStrings.Get((int)LocalizedMessages.Path);
      public static readonly string COMPRESS = LocalizeStrings.Get((int)LocalizedMessages.Compress);
      public static readonly string COMPRESSFILE = LocalizeStrings.Get((int)LocalizedMessages.CompressFile);
      public static readonly string COPY = LocalizeStrings.Get((int)LocalizedMessages.Copy);
      public static readonly string FILE = LocalizeStrings.Get((int)LocalizedMessages.File);
      public static readonly string TO = LocalizeStrings.Get((int)LocalizedMessages.To);
      public static readonly string DECRYPT = LocalizeStrings.Get((int)LocalizedMessages.Decrypt);
      public static readonly string DELETE = LocalizeStrings.Get((int)LocalizedMessages.Delete);
      public static readonly string ENCRYPT = LocalizeStrings.Get((int)LocalizedMessages.Encrypt);
      public static readonly string HIDE = LocalizeStrings.Get((int)LocalizedMessages.Hide);
      public static readonly string MOVE = LocalizeStrings.Get((int)LocalizedMessages.Move);
      public static readonly string SETREADONLY = LocalizeStrings.Get((int)LocalizedMessages.SetReadOnly);
      public static readonly string REMOVEREADONLY = LocalizeStrings.Get((int)LocalizedMessages.RemoveReadOnly);
      public static readonly string UNCOMPRESS = LocalizeStrings.Get((int)LocalizedMessages.Uncompress);
      public static readonly string UNHIDE = LocalizeStrings.Get((int)LocalizedMessages.Unhide);
      public static readonly string CREATEVIDEO = LocalizeStrings.Get((int)LocalizedMessages.CreateVideo);
      public static readonly string ADDAUDIO = LocalizeStrings.Get((int)LocalizedMessages.AddAudio);
      public static readonly string READFILE = LocalizeStrings.Get((int)LocalizedMessages.ReadFile);
      public static readonly string ADDVIDEO = LocalizeStrings.Get((int)LocalizedMessages.AddVideo);
      public static readonly string EMPTYRECYCLEBIN = LocalizeStrings.Get((int)LocalizedMessages.EmptyRecycleBin);
      public static readonly string CONFIRM = LocalizeStrings.Get((int)LocalizedMessages.Confirm);
    }
    #endregion

    #region Skin
    public struct Skin
    {
      public static readonly string MENULEFT = LocalizeStrings.Get((int)LocalizedMessages.MenuLeft);
      public static readonly string MENURIGHT = LocalizeStrings.Get((int)LocalizedMessages.MenuRight);
    }
    #endregion

    #region View
    public struct View
    {
      public static readonly string FOLDER = LocalizeStrings.Get((int)LocalizedMessages.Folder);
      public static readonly string CD = LocalizeStrings.Get((int)LocalizedMessages.CD);
      public static readonly string HDD = LocalizeStrings.Get((int)LocalizedMessages.HDD);
      public static readonly string RAMDISK = LocalizeStrings.Get((int)LocalizedMessages.RamDisk);
      public static readonly string NETWORK = LocalizeStrings.Get((int)LocalizedMessages.Network);
      public static readonly string REMOVEABLE = LocalizeStrings.Get((int)LocalizedMessages.Removeable);
      public static readonly string MENU = LocalizeStrings.Get((int)LocalizedMessages.Menu);
      public static readonly string SELECTDRIVE = LocalizeStrings.Get((int)LocalizedMessages.SelectDrive);
      public static readonly string BROWSENETWORK = LocalizeStrings.Get((int)LocalizedMessages.BrowseNetwork);
      public static readonly string RENAME = LocalizeStrings.Get((int)LocalizedMessages.Rename);
      public static readonly string CREATEDIR = LocalizeStrings.Get((int)LocalizedMessages.CreateDir);
      public static readonly string ENCRYPT2 = LocalizeStrings.Get((int)LocalizedMessages.Encrypt2);
      public static readonly string COMPRESS3 = LocalizeStrings.Get((int)LocalizedMessages.Compress3);
      public static readonly string HIDEUNHIDE = LocalizeStrings.Get((int)LocalizedMessages.HideUnhide);
      public static readonly string ADDREADONLY = LocalizeStrings.Get((int)LocalizedMessages.AddReadOnly);
      public static readonly string CREATEAUDIODIR = LocalizeStrings.Get((int)LocalizedMessages.CreateAudioDir);
      public static readonly string CREATEVIDEODIR = LocalizeStrings.Get((int)LocalizedMessages.CreateVideoDir);
      public static readonly string CREATEAUDIOSEL = LocalizeStrings.Get((int)LocalizedMessages.CreateAudioSel);
      public static readonly string CREATEVIDEOSEL = LocalizeStrings.Get((int)LocalizedMessages.CreateVideoSel);
      public static readonly string ADDAUDIOSEL = LocalizeStrings.Get((int)LocalizedMessages.AddAudioSel);
      public static readonly string ADDVIDEOSEL = LocalizeStrings.Get((int)LocalizedMessages.AddVideoSel);
      public static readonly string SELECTALL = LocalizeStrings.Get((int)LocalizedMessages.SelectAll);
      public static readonly string DISABLESEL = LocalizeStrings.Get((int)LocalizedMessages.DisableSel);
      public static readonly string DISABLESELMODE = LocalizeStrings.Get((int)LocalizedMessages.DisableSelMode);
      public static readonly string ENABLESELMODE = LocalizeStrings.Get((int)LocalizedMessages.EnableSelMode);
      public static readonly string FILEPREVIEW = LocalizeStrings.Get((int)LocalizedMessages.FilePreview);
      public static readonly string NOPREVIEW = LocalizeStrings.Get((int)LocalizedMessages.NoPreview);
      public static readonly string OPENTEXT = LocalizeStrings.Get((int)LocalizedMessages.OpenText);
      public static readonly string ATTRIBUTES = LocalizeStrings.Get((int)LocalizedMessages.Attributes);
      public static readonly string HIDDEN = LocalizeStrings.Get((int)LocalizedMessages.Hidden);
      public static readonly string READONLY = LocalizeStrings.Get((int)LocalizedMessages.ReadOnly);
      public static readonly string SYSTEMFILE = LocalizeStrings.Get((int)LocalizedMessages.SystemFile);
      public static readonly string COMPRESSED = LocalizeStrings.Get((int)LocalizedMessages.Compressed);
      public static readonly string ENCRYPTED = LocalizeStrings.Get((int)LocalizedMessages.Encrypted);
      public static readonly string NONE = LocalizeStrings.Get((int)LocalizedMessages.None);
      public static readonly string CREATED = LocalizeStrings.Get((int)LocalizedMessages.Created);
      public static readonly string ACCESSED = LocalizeStrings.Get((int)LocalizedMessages.Accessed);
      public static readonly string WRITTEN = LocalizeStrings.Get((int)LocalizedMessages.Written);
      public static readonly string SYSTEMDIR = LocalizeStrings.Get((int)LocalizedMessages.SystemDir);
      public static readonly string TVSIMPORTPATH = LocalizeStrings.Get((int)LocalizedMessages.TVSImportPath);
      public static readonly string MOVPICSIMPORTPATH = LocalizeStrings.Get((int)LocalizedMessages.MOVPICSImportPath);
      public static readonly string IMPORTPATHALREADYEXIST = LocalizeStrings.Get((int)LocalizedMessages.ImportPathAlreadyExist);
      public static readonly string IMPORTPATHADDED = LocalizeStrings.Get((int)LocalizedMessages.ImportPathAdded);
      public static readonly string SELECTSHARE = LocalizeStrings.Get((int)LocalizedMessages.SelectShare);
      public static readonly string NAME = LocalizeStrings.Get((int)LocalizedMessages.Name);
      public static readonly string WARNING = LocalizeStrings.Get((int)LocalizedMessages.Warning);
      public static readonly string SUCCESS = LocalizeStrings.Get((int)LocalizedMessages.Success);
    }
    #endregion

    #region Operation
    public struct Operation
    {
      public static readonly string COPYFILE = LocalizeStrings.Get((int)LocalizedMessages.CopyFile);
      public static readonly string FROM = LocalizeStrings.Get((int)LocalizedMessages.From);
      public static readonly string COPYDIR = LocalizeStrings.Get((int)LocalizedMessages.CopyDir);
      public static readonly string COPYINGFILE = LocalizeStrings.Get((int)LocalizedMessages.CopyingFile);
      public static readonly string THEFILE = LocalizeStrings.Get((int)LocalizedMessages.TheFile);
      public static readonly string ALREADYEXIST = LocalizeStrings.Get((int)LocalizedMessages.AlreadyExist);
      public static readonly string OVERWRITE = LocalizeStrings.Get((int)LocalizedMessages.Overwrite);
      public static readonly string MOVEFILE = LocalizeStrings.Get((int)LocalizedMessages.MoveFile);
      public static readonly string MOVEDIR = LocalizeStrings.Get((int)LocalizedMessages.MoveDir);
      public static readonly string MOVINGFILE = LocalizeStrings.Get((int)LocalizedMessages.MovingFile);
      public static readonly string MOVINGDIR = LocalizeStrings.Get((int)LocalizedMessages.MovingDir);
      public static readonly string THEDIR = LocalizeStrings.Get((int)LocalizedMessages.TheDir);
      public static readonly string DELETEDIR = LocalizeStrings.Get((int)LocalizedMessages.DeleteDir);
      public static readonly string WANTDELETE = LocalizeStrings.Get((int)LocalizedMessages.WantDelete);
      public static readonly string AFTERDELETE = LocalizeStrings.Get((int)LocalizedMessages.AfterDelete);
      public static readonly string DELETEFILE = LocalizeStrings.Get((int)LocalizedMessages.DeleteFile);
      public static readonly string ERROR = LocalizeStrings.Get((int)LocalizedMessages.Error);
      public static readonly string CANTRENAMEDIR = LocalizeStrings.Get((int)LocalizedMessages.CantRenameDir);
      public static readonly string CANTRENAMEFILE = LocalizeStrings.Get((int)LocalizedMessages.CantRenameFile);
      public static readonly string NEWFOLDER = LocalizeStrings.Get((int)LocalizedMessages.NewFolder);
      public static readonly string CANTCREATEDIR = LocalizeStrings.Get((int)LocalizedMessages.CantCreateDir);
      public static readonly string ENCRYPTDECRYPT = LocalizeStrings.Get((int)LocalizedMessages.EncryptDecrypt);
      public static readonly string CHANGEENCRYPT = LocalizeStrings.Get((int)LocalizedMessages.ChangeEncrypt);
      public static readonly string ALLSUBDIR = LocalizeStrings.Get((int)LocalizedMessages.AllSubdir);
      public static readonly string CURRENTFOLDER = LocalizeStrings.Get((int)LocalizedMessages.CurrentFolder);
      public static readonly string CHANGECOMPRESS = LocalizeStrings.Get((int)LocalizedMessages.ChangeCompress);
      public static readonly string HIDEUNHIDESELECT = LocalizeStrings.Get((int)LocalizedMessages.HideUnhideSelect);
      public static readonly string HIDESELECT = LocalizeStrings.Get((int)LocalizedMessages.HideSelect);
      public static readonly string UNHIDESELECT = LocalizeStrings.Get((int)LocalizedMessages.UnhideSelect);
      public static readonly string CHANGEHIDE = LocalizeStrings.Get((int)LocalizedMessages.ChangeHide);
      public static readonly string SETREMOVEFLAGS = LocalizeStrings.Get((int)LocalizedMessages.SetRemoveFlags);
      public static readonly string SETFLAGS = LocalizeStrings.Get((int)LocalizedMessages.SetFlags);
      public static readonly string REMOVEFLAGS = LocalizeStrings.Get((int)LocalizedMessages.RemoveFlags);
      public static readonly string SETREMOVEFLAG = LocalizeStrings.Get((int)LocalizedMessages.SetRemoveFlag);
      public static readonly string CHANGEFLAG = LocalizeStrings.Get((int)LocalizedMessages.ChangeFlag);
      public static readonly string UNABLETOEMPTYRECYCLEBIN = LocalizeStrings.Get((int)LocalizedMessages.UnableToEmptyRecycleBin);
    }
    #endregion

    #region Playlist
    public struct Playlist
    {
      public static readonly string NEWAUDIOPLAYLIST = LocalizeStrings.Get((int)LocalizedMessages.NewAudioPlaylist);
      public static readonly string INCLUDEAUDIOFILES = LocalizeStrings.Get((int)LocalizedMessages.IncludeAudioFiles);
      public static readonly string CURRENTFOLDERSUBDIR = LocalizeStrings.Get((int)LocalizedMessages.CurrentFolderSubdir);
      public static readonly string NOAUDIOFILESFOUND = LocalizeStrings.Get((int)LocalizedMessages.NoAudioFilesFound);
      public static readonly string NEWVIDEOPLAYLIST = LocalizeStrings.Get((int)LocalizedMessages.NewVideoPlaylist);
      public static readonly string INCLUDEVIDEOFILES = LocalizeStrings.Get((int)LocalizedMessages.IncludeVideoFiles);
      public static readonly string NOVIDEOFILESFOUND = LocalizeStrings.Get((int)LocalizedMessages.NoVideoFilesFound);
      public static readonly string NOPLAYLIST = LocalizeStrings.Get((int)LocalizedMessages.NoPlaylist);
      public static readonly string NOPLAYLISTDIR = LocalizeStrings.Get((int)LocalizedMessages.NoPlaylistDir);
      public static readonly string SELECTPLAYLIST = LocalizeStrings.Get((int)LocalizedMessages.SelectPlaylist);
    }
    #endregion
  }
}
