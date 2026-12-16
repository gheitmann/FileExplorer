/* GUIDialogOperation.cs
 * 
 * 
 * File created on: 27.07.2006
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
using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;
using System.Threading;

using Action = MediaPortal.GUI.Library.Action;

namespace FileExplorer.Dialogs
{
  /// <summary>
  /// This class shows a dialog which shows information about
  /// operations done by DrivesView class.
  /// </summary>
  //public class GUIDialogOperation : GUIWindow, IRenderLayer
  public class GUIDialogOperation : GUIDialogWindow
  {
    #region enum DialogType
    /// <summary>
    /// Available dialogtypes.
    /// </summary>
    public enum DialogType : int
    {
      COPY = 0,
      MOVE = 1,
      DELETE = 2,
      ENCRYPT = 3,
      DECRYPT = 4,
      COMPRESS = 5,
      UNCOMPRESS = 6,
      HIDE = 7,
      UNHIDE = 8,
      READONLY_FLAG_ADD = 9,
      READONLY_FLAG_REMOVE = 10,
      AUDIO_PLAYLIST_CREATE = 11,
      VIDEO_PLAYLIST_CREATE = 12,
      AUDIO_PLAYLIST_ADD = 13,
      VIDEO_PLAYLIST_ADD = 14
    };
    #endregion

    #region vars
    // private int parentID;
    // private bool running = false;

    private DialogType type = 0;

    // private string file = string.Empty;
    // private string to = string.Empty;

    private Thread processThread = null;

    readonly object pauseLock = new object();
    bool paused = false;
    #endregion

    #region skin vars
    [SkinControlAttribute(2)] private GUILabelControl lblHeading = null;
    [SkinControlAttribute(3)] private GUILabelControl lblText1 = null;
    [SkinControlAttribute(4)] private GUILabelControl lblText2 = null;
    #endregion

    #region public members

    public bool Paused
    {
      get
      {
        return paused;
      }
      set
      {
        lock (pauseLock)
        {
          paused = true;
        }
      }
    }

    /*
    /// <summary>
    /// Shows the dialog and waits until the user has closed it. - Obsolete, not used
    /// </summary>
    /// <param name="parentID">Parentwindow id.</param>
    public void DoModal(int parentID)
    {
      this.parentID = parentID;

      if (GUIWindowManager.GetWindow(parentID) == null)
      {
        this.parentID = 0;
        return;
      }

      GUIWindowManager.IsSwitchingToNewWindow = true;
      try
      {
        GUIWindowManager.RouteToWindow(GetID);

        // activate this window...
        GUIMessage msg = new GUIMessage(GUIMessage.MessageType.GUI_MSG_WINDOW_INIT, GetID, 0, 0, -1, 0, null);
        OnMessage(msg);
      }
      finally
      {
        GUIWindowManager.IsSwitchingToNewWindow = false;
      }

      GUILayerManager.RegisterLayer(this, GUILayerManager.LayerType.Dialog);
      running = true;
      while (running && GUIGraphicsContext.CurrentState == GUIGraphicsContext.State.RUNNING)
      {
        GUIWindowManager.Process();
      }

      Close();
    }
    */
    
    
    /// <summary>
    /// Shows the dialog.
    /// </summary>
    /// <param name="parentID">Parentwindow id.</param>
    public void Show(int ParentID)
    {
      if (!_running)
      {
        PageLoad(ParentID);
      }
      
      //DoModal(parentID);
      /*
      this.parentID = parentID;

      if (GUIWindowManager.GetWindow(parentID) == null)
      {
        this.parentID = 0;
        return;
      }

      GUIWindowManager.IsSwitchingToNewWindow = true;
      try
      {
        GUIWindowManager.RouteToWindow(GetID);

        // activate this window
        GUIMessage msg = new GUIMessage(GUIMessage.MessageType.GUI_MSG_WINDOW_INIT, GetID, 0, 0, 0, 0, null);
        OnMessage(msg);
      }
      finally
      {
        GUIWindowManager.IsSwitchingToNewWindow = false;
      }

      running = true;

      GUIWindowManager.Process();
      */

      processThread = new Thread(new ThreadStart(this.ProcessThread));
      processThread.Start();
    }

    /// <summary>
    /// Closes the dialog. Only available if the dialog was shown using Show().
    /// </summary>
    public void Close()
    {
      this.OnAction(new Action(Action.ActionType.ACTION_CLOSE_DIALOG, 0, 0));
      processThread.Abort();
      processThread = null;
    }

    /// <summary>
    /// Sets/returns the dialogtype.
    /// </summary>
    public DialogType Type
    {
      get { return type; }
      set { SetType(value); }
    }

    /// <summary>
    /// Sets the dialogtype.
    /// </summary>
    /// <param name="type">Dialogtype.</param>
    public void SetType(DialogType type)
    {
      this.type = type;

      switch (type)
      {
        case DialogType.AUDIO_PLAYLIST_CREATE:
          //					lblHeading.Label = "Create Audio Playlist";
          //					lblText1.Label = "Adding File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.CREATEAUDIO;
          lblText1.Label = Constants.Dialog.ADDFILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.COMPRESS:
          //					lblHeading.Label = "Compressing";
          //					lblText1.Label = "Compressing File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.COMPRESS;
          lblText1.Label = Constants.Dialog.COMPRESSFILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.COPY:
          //					lblHeading.Label = "Copy";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "To: ";
          lblHeading.Label = Constants.Dialog.COPY;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.TO;
          break;
        case DialogType.DECRYPT:
          //					lblHeading.Label = "Decrypting";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.DECRYPT;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.DELETE:
          //					lblHeading.Label = "Delete";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.DELETE;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.ENCRYPT:
          //					lblHeading.Label = "Encrypting";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.ENCRYPT;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.HIDE:
          //					lblHeading.Label = "Hide";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.HIDE;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.MOVE:
          //					lblHeading.Label = "Move";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "To: ";
          lblHeading.Label = Constants.Dialog.MOVE;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.TO;
          break;
        case DialogType.READONLY_FLAG_ADD:
          //					lblHeading.Label = "Set readonly flag";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.SETREADONLY;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.READONLY_FLAG_REMOVE:
          //					lblHeading.Label = "Remove readonly flag";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.REMOVEREADONLY;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.UNCOMPRESS:
          //					lblHeading.Label = "Uncompressing";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.UNCOMPRESS;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.UNHIDE:
          //					lblHeading.Label = "Unhide";
          //					lblText1.Label = "File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.UNHIDE;
          lblText1.Label = Constants.Dialog.FILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.VIDEO_PLAYLIST_CREATE:
          //					lblHeading.Label = "Create Video Playlist";
          //					lblText1.Label = "Adding File: ";
          //					lblText2.Label = "Path: ";
          lblHeading.Label = Constants.Dialog.CREATEVIDEO;
          lblText1.Label = Constants.Dialog.ADDFILE;
          lblText2.Label = Constants.Dialog.PATH;
          break;
        case DialogType.AUDIO_PLAYLIST_ADD:
          //					lblHeading.Label = "Add to Audio Playlist";
          //					lblText1.Label = "Reading files . . . ";
          lblHeading.Label = Constants.Dialog.ADDAUDIO;
          lblText1.Label = Constants.Dialog.READFILE;
          lblText2.Label = string.Empty;
          break;
        case DialogType.VIDEO_PLAYLIST_ADD:
          //					lblHeading.Label = "Add to Video Playlist";
          //					lblText1.Label = "Reading files . . . ";
          lblHeading.Label = Constants.Dialog.ADDVIDEO;
          lblText1.Label = Constants.Dialog.READFILE;
          lblText2.Label = string.Empty;
          break;
      }
    }

    public void SetCurrentFile(string file)
    {
      CheckRunning();

      SuspendThread();
      //this.file = file;
      //			lblText1.Label = "File: " + file;
      lblText1.Label = Constants.Dialog.FILE + file;
      GUIWindowManager.Process();
      ResumeThread();
    }

    public void SetToPath(string path)
    {
      CheckRunning();

      SuspendThread();
      /*
      if (path.Length > 30)
      {
        path = path.Substring(0, 3) + "..\\" + GetFilename(path);
      }
      */
      //this.to = path;
      //			lblText2.Label = "To: " + path;
      lblText2.Label = Constants.Dialog.TO + path;
      GUIWindowManager.Process();
      ResumeThread();
    }

    public void SetPath(string path)
    {
      CheckRunning();

      SuspendThread();
      /*
      if (path.Length > 30)
      {
        path = path.Substring(0, 3) + "..\\" + GetFilename(path);
      }
      */
      //			lblText2.Label = "Path: " + path;
      lblText2.Label = Constants.Dialog.PATH + path;
      ResumeThread();
    }

    /// <summary>
    /// Adds text to the dialog's first label.
    /// </summary>
    /// <param name="text">Text</param>
    public void SetText(string text)
    {
      CheckRunning();

      SuspendThread();
      lblText1.Label = text;
      lblText2.Label = string.Empty;
      ResumeThread();
    }

    /// <summary>
    /// Adds text to the dialog's first and second label.
    /// </summary>
    /// <param name="text1">Text for label 1.</param>
    /// <param name="text2">Text for label 2.</param>
    public void SetText(string text1, string text2)
    {
      CheckRunning();

      SuspendThread();
      lblText1.Label = text1;
      lblText2.Label = text2;
      ResumeThread();
    }
    #endregion

    #region private members
    private void ProcessThread()
    {
      while (_running && GUIGraphicsContext.CurrentState == GUIGraphicsContext.State.RUNNING)
      {
        if (!Paused)
        {
          //Log.Debug("Process in thread");
          GUIWindowManager.Process();
        }
      }
    }

    private void SuspendThread()
    {
      Paused = true;
    }

    private void ResumeThread()
    {
      Paused = false;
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

    private void CheckRunning()
    {
      if (processThread == null)
      {
        Reset();
        Type = this.type;
        Show(GUIWindowManager.ActiveWindow);
      }
    }
    #endregion

    #region Overrides
    public override int GetID
    {
      get { return Constants.WindowIDs.DIALOGOPERATION; }
      set { base.GetID = value; }
    }

    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + "\\File Explorer_dialog.xml");
    }

    public override void Reset()
    {
      base.Reset();
    }
    
    /*
    public override void OnAction(Action action)
    {
      if (action.wID == Action.ActionType.ACTION_CLOSE_DIALOG || action.wID == Action.ActionType.ACTION_PREVIOUS_MENU)
      {
        GUIMessage msg = new GUIMessage(GUIMessage.MessageType.GUI_MSG_WINDOW_DEINIT, GetID, 0, 0, 0, 0, null);
        OnMessage(msg);

        return;
      }

      base.OnAction(action);
    }
    */

    /*
    public override bool OnMessage(GUIMessage message)
    {
      if (message.TargetWindowId == GetID && message.Message == GUIMessage.MessageType.GUI_MSG_WINDOW_DEINIT)
      {
        GUIWindowManager.IsSwitchingToNewWindow = true;

        bool result = false;
        lock (this)
        {
          Dispose();
          DeInitControls();
          GUILayerManager.UnRegisterLayer(this);

          GUIWindowManager.UnRoute();
          running = false;

          result = base.OnMessage(message);

          GUIMessage msg = new GUIMessage(GUIMessage.MessageType.GUI_MSG_WINDOW_INIT, parentID, 0, 0, -1, 0, null);
          OnMessage(msg); 
          //GUIWindowManager.ActivateWindow(parentID);
          
          parentID = 0;

        }
        GUIWindowManager.IsSwitchingToNewWindow = false;
        return result;
      }
      else if (message.TargetWindowId == GetID && message.Message == GUIMessage.MessageType.GUI_MSG_WINDOW_INIT)
      {
        bool result = base.OnMessage(message);
        GUILayerManager.RegisterLayer(this, GUILayerManager.LayerType.Dialog);
        return result;
      }
      return base.OnMessage(message);
    }
    */

    /*
    protected override void OnPageLoad()
    {

    }
    */
    #endregion

    /*
    #region IRenderLayer
    public bool ShouldRenderLayer()
    {
      return true;
    }

    public void RenderLayer(float timePassed)
    {
      if (running)
      {
        Render(timePassed);
      }
    }
    #endregion
    */
  }
}
