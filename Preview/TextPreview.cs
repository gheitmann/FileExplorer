/* StreamingPreview.cs
 * 
 * 
 * File created on: 19.07.2006
 * Version        : 0.1
 * 
 * 
 * Copyright (C) 2006 Andreas Groß (contact: sinusarts@gmx.net)
 *
 * Class based on sources from Dialogs.dll source.
 * Copyright (C) 2005-2006 Team MediaProtal (http://www.team-mediaportal.com)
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
using System.IO;
using MediaPortal.GUI.Library;
using MediaPortal.Dialogs;

using Action = MediaPortal.GUI.Library.Action;

namespace FileExplorer.Preview
{
  /// <summary>
  /// Description of TextPreview.
  /// </summary>
  //public class TextPreview : GUIWindow, ISetupForm, IRenderLayer
  public class TextPreview : GUIDialogWindow
  {
    #region vars
    //private int parentID;
    //private bool running = false;

    [SkinControlAttribute(2)]
    protected GUITextControl textArea = null;
    [SkinControlAttribute(4)]
    protected GUILabelControl labelHeading = null;
    #endregion

    #region public members
    /*
    public void DoModal(int parentID)
    {
      this.parentID = parentID;

      GUIWindow win = GUIWindowManager.GetWindow(parentID);

      GUIWindowManager.IsSwitchingToNewWindow = true;
      GUIWindowManager.RouteToWindow(GetID);

      // activate this window
      GUIMessage msg = new GUIMessage(GUIMessage.MessageType.GUI_MSG_WINDOW_INIT, GetID, 0, 0, 0, 0, null);
      OnMessage(msg);

      GUIWindowManager.IsSwitchingToNewWindow = false;

      running = true;
      while (running && GUIGraphicsContext.CurrentState == GUIGraphicsContext.State.RUNNING)
      {
        GUIWindowManager.Process();
      }
    }
    */

    public bool LoadTextFile(string strFile)
    {
      Reset();
     
      textArea.OnMessage(new GUIMessage(GUIMessage.MessageType.GUI_MSG_LABEL_RESET, GetID, 0, textArea.GetID, 0, 0, null));
      if (labelHeading != null)
        labelHeading.OnMessage(new GUIMessage(GUIMessage.MessageType.GUI_MSG_LABEL_RESET, GetID, 0, labelHeading.GetID, 0, 0, null));

      System.IO.StreamReader r = null;
      bool b = true;
      try
      {
        r = System.IO.File.OpenText(strFile);
      }
      catch (Exception e)
      {
        ExceptionViewer.ShowException(e);
        b = false;
      }

      string line;
      string output = string.Empty;
      int lines = 0;
      int maxLines = 1000;

      while (((line = r.ReadLine()) != null) && (lines != maxLines))
      {
        output += line + "\n";

        lines++;
      }

      if ((lines == maxLines) && (r.ReadLine() != null))
      {
        output += "\n...";
      }

      if (labelHeading != null)
        labelHeading.Label = Path.GetFileName(strFile);
      textArea.Label = output;
      return b;
    }
    #endregion

    #region ISetupForm members
    /*

    /// <summary>
    /// Returns the name of the plugin which is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string PluginName()
    {
      return "Text Viewer";
    }

    /// <summary>
    /// Returns the description of the plugin is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string Description()
    {
      return "Text Viewer used by File Explorer";
    }

    /// <summary>
    /// Returns the author of the plugin which is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string Author()
    {
      return Constants.PlugInInfo.AUTHOR;
    }

    /// <summary>
    /// show the setup dialog
    /// </summary>
    public void ShowPlugin()
    {

    }

    /// <summary>
    /// Indicates whether plugin can be enabled/disabled
    /// </summary>
    /// <returns></returns>
    public bool CanEnable()
    {
      return false;
    }

    /// <summary>
    /// get ID of windowplugin belonging to this setup
    /// </summary>
    /// <returns></returns>
    public int GetWindowId()
    {
      return Constants.WindowIDs.TEXTVIEWER;
    }

    /// <summary>
    /// Indicates if plugin is enabled by default
    /// </summary>
    /// <returns></returns>
    public bool DefaultEnabled()
    {
      return true;
    }

    /// <summary>
    /// indicates if a plugin has its own setup screen
    /// </summary>
    /// <returns></returns>
    public bool HasSetup()
    {
      return false;
    }

    /// <summary>
    /// If the plugin should have its own button on the home menu of Mediaportal then it
    /// should return true to this method, otherwise if it should not be on home
    /// it should return false
    /// </summary>
    /// <param name="strButtonText">text the button should have</param>
    /// <param name="strButtonImage">image for the button, or empty for default</param>
    /// <param name="strButtonImageFocus">image for the button, or empty for default</param>
    /// <param name="strPictureImage">subpicture for the button or empty for none</param>
    /// <returns>true  : plugin needs its own button on home
    ///          false : plugin does not need its own button on home</returns>
    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = String.Empty;
      strButtonImage = String.Empty;
      strButtonImageFocus = String.Empty;
      strPictureImage = String.Format("hover_{0}.png", "File Explorer"); ;

      return false;
    }
    */

    #endregion

    #region Overrides
    public override int GetID
    {
      get { return Constants.WindowIDs.TEXTVIEWER; }
      set { base.GetID = value; }
    }

    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + "\\File Explorer_textpreview.xml");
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
      if (message.Message == GUIMessage.MessageType.GUI_MSG_WINDOW_DEINIT)
      {
        GUIWindowManager.IsSwitchingToNewWindow = true;

        lock (this)
        {
          //FreeResources();
          Dispose();
          DeInitControls();
          GUILayerManager.UnRegisterLayer(this);

          GUIWindowManager.UnRoute();
          running = false;
        }

        GUIWindowManager.IsSwitchingToNewWindow = false;
      }
      else if (message.Message == GUIMessage.MessageType.GUI_MSG_WINDOW_INIT)
      {
        base.OnMessage(message);
        GUILayerManager.RegisterLayer(this, GUILayerManager.LayerType.Dialog);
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
      Render(timePassed);
    }
    #endregion
    */
  }
}
