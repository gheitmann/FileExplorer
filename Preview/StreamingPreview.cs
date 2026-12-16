/* StreamingPlayer.cs
 * 
 * 
 * File created on: 22.07.2006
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
using System.Runtime.InteropServices;
using MediaPortal.GUI.Library;

namespace Explorer.Preview
{
  /// <summary>
  /// Description of StreamingPlayer.
  /// </summary>
  public class StreamingPreview : GUIWindow, ISetupForm, IRenderLayer
  {
    #region static members
    [DllImport("./Plugins/Windows/FileExplorer/fmod.dll")]
    protected static extern bool FSOUND_Init(int mixrate, int maxsoftwarechannels, uint flags);

    [DllImport("./Plugins/Windows/FileExplorer/fmod.dll")]
    protected static extern void FSOUND_Close();

    [DllImport("./Plugins/Windows/FileExplorer/fmod.dll")]
    protected static extern IntPtr FSOUND_Stream_Open(string name_or_data, uint mode, int offset, int length);

    [DllImport("./Plugins/Windows/FileExplorer/fmod.dll")]
    protected static extern bool FSOUND_Stream_Close(IntPtr stream);

    [DllImport("./Plugins/Windows/FileExplorer/fmod.dll")]
    protected static extern int FSOUND_Stream_Play(int channel, IntPtr stream);

    [DllImport("./Plugins/Windows/FileExplorer/fmod.dll")]
    protected static extern bool FSOUND_Stream_Stop(IntPtr stream);
    #endregion

    #region vars
    private IntPtr pFile = IntPtr.Zero;
    private string file = string.Empty;
    private int parentID;
    private bool running = false;

    private bool paused = false;
    #endregion

    #region public members
    public void OpenFile(string file)
    {
      StreamingPreview.FSOUND_Init(44100, 32, 0);
      pFile = StreamingPreview.FSOUND_Stream_Open(file, 304, 0, 0);
      this.file = file;
    }

    public void CloseFile()
    {
      StreamingPreview.FSOUND_Stream_Close(pFile);
      StreamingPreview.FSOUND_Close();
    }

    public void PlayFile()
    {
      paused = MediaPortal.Player.g_Player.Paused;
      if (!paused) MediaPortal.Player.g_Player.Pause();
      StreamingPreview.FSOUND_Stream_Play(-1, pFile);
    }

    public void StopFile()
    {
      StreamingPreview.FSOUND_Stream_Stop(pFile);
      if (!paused) MediaPortal.Player.g_Player.Pause();
    }

    public void DoModal(int parentID)
    {
      GUIControl.SetControlLabel(GetID, 2, "Player");
      GUIControl.SetControlLabel(GetID, 3, "Playing file . . .");

      if (file.Length > 20)
      {
        string f = file.Substring(0, 3) + "...\\";
        int index = file.LastIndexOf("\\");
        if (index != -1)
        {
          f += file.Substring(index + 1);
        }

        GUIControl.SetControlLabel(GetID, 4, f);
      }
      else
      {
        GUIControl.SetControlLabel(GetID, 4, file);
      }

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
    #endregion

    #region ISetupForm members
    /// <summary>
    /// Returns the name of the plugin which is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string PluginName()
    {
      return "Streaming Player";
    }

    /// <summary>
    /// Returns the description of the plugin is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string Description()
    {
      return "Streaming Player used by File Explorer";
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
      return Constants.WindowIDs.STREAMINGVIEWER;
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
      strPictureImage = String.Empty;

      return false;
    }
    #endregion

    #region Overrides
    public override int GetID
    {
      get { return Constants.WindowIDs.STREAMINGVIEWER; }
      set { base.GetID = value; }
    }

    public override bool Init()
    {
      /*System.IO.StreamWriter w = System.IO.File.CreateText(GUIGraphicsContext.Skin + "\\explorer_musicpreview.xml");
      w.WriteLine("<window>");
      w.WriteLine("<id>557314</id>");
      w.WriteLine("<defaultcontrol>10</defaultcontrol>");
      w.WriteLine("<allowoverlay>no</allowoverlay>");
      w.WriteLine("<controls>");
      w.WriteLine("<control>");
      w.WriteLine("<type>image</type>"); 
      w.WriteLine("<id>0</id>");
      w.WriteLine("<posX>177</posX>");
      w.WriteLine("<posY>225</posY>");
      w.WriteLine("<width>409</width>"); 
      w.WriteLine("<height>202</height>"); 
      w.WriteLine("<texture>dialog_background.png</texture>");
      w.WriteLine("</control>");
      w.WriteLine("<control>");
      w.WriteLine("<description>dialog Heading</description>"); 
      w.WriteLine("<type>label</type>");
      w.WriteLine("<id>2</id>");
      w.WriteLine("<posX>190</posX>");
      w.WriteLine("<posY>230</posY>");
      w.WriteLine("<label></label>");
      w.WriteLine("<font>font13</font>");
      w.WriteLine("<textcolor>ffffffff</textcolor>");
      w.WriteLine("</control>");
      w.WriteLine("<control>");
      w.WriteLine("<description>dialog line 1</description>");
      w.WriteLine("<type>label</type>");
      w.WriteLine("<id>3</id>");
      w.WriteLine("<posX>190</posX>");
      w.WriteLine("<posY>260</posY>");
      w.WriteLine("<label></label>");
      w.WriteLine("<font>font13</font>"); 
      w.WriteLine("<textcolor>ffffffff</textcolor>");
      w.WriteLine("</control>");
      w.WriteLine("<control>");
      w.WriteLine("<description>dialog line 2</description>");
      w.WriteLine("<type>label</type>");
      w.WriteLine("<id>4</id>");
      w.WriteLine("<posX>190</posX>");
      w.WriteLine("<posY>280</posY>");
      w.WriteLine("<label></label>");
      w.WriteLine("<font>font13</font>");
      w.WriteLine("<textcolor>ffffffff</textcolor>");
      w.WriteLine("</control>");
      w.WriteLine("<control>");
      w.WriteLine("<description>OK button</description>");
      w.WriteLine("<type>button</type>");
      w.WriteLine("<id>10</id>");
      w.WriteLine("<posX>435</posX>");
      w.WriteLine("<posY>355</posY>");
      w.WriteLine("<textXOff>10</textXOff>");
      w.WriteLine("<textYOff>7</textYOff>");
      w.WriteLine("<width>105</width>");
      w.WriteLine("<height>38</height>");
      w.WriteLine("<textureFocus>small_button_focus.png</textureFocus>");
      w.WriteLine("<textureNoFocus>small_button_nofocus.png</textureNoFocus>");
      w.WriteLine("<label>186</label>"); 
      w.WriteLine("<onleft>10</onleft>"); 
      w.WriteLine("<onright>10</onright>"); 
      w.WriteLine("<onup>10</onup>"); 
      w.WriteLine("<ondown>10</ondown>"); 
      w.WriteLine("</control>");
      w.WriteLine("</controls>");
      w.WriteLine("</window>");
      w.Close();*/

      return Load(GUIGraphicsContext.Skin + "\\explorer_musicpreview.xml");
    }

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

    public override bool OnMessage(GUIMessage message)
    {
      if (message.Message == GUIMessage.MessageType.GUI_MSG_WINDOW_DEINIT)
      {
        GUIWindowManager.IsSwitchingToNewWindow = true;

        lock (this)
        {
          FreeResources();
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
      else if (message.Message == GUIMessage.MessageType.GUI_MSG_CLICKED)
      {
        if (message.SenderControlId == 10)
        {
          base.OnMessage(message);
          OnAction(new Action(Action.ActionType.ACTION_CLOSE_DIALOG, 0, 0));
          return true;
        }
      }

      return base.OnMessage(message);
    }

    protected override void OnPageLoad()
    {

    }
    #endregion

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
  }
}
