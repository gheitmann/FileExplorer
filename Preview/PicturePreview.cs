/* PicturePreview.cs
 * 
 * 
 * File created on: 24.07.2006
 * Version        : 0.1
 * 
 * 
 * Copyright (C) 2006 Andreas Groß (contact: sinusarts@gmx.net)
 *
 * Function DoModal() was copied from Dialogs.dll source and
 * modified by Andreas Groß.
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
using MediaPortal.GUI.Library;
using System.Collections;
using MediaPortal.Util;
using Direct3D = Microsoft.DirectX.Direct3D;

namespace Explorer.Preview
{
  /// <summary>
  /// Description of PicturePreview.
  /// </summary>
  public class PicturePreview : GUIWindow, ISetupForm, IRenderLayer
  {
    #region vars
    private int parentID;
    private bool running = false;

    private string path = null;
    private ArrayList lstFiles = null;
    private string[] files = null;
    private int index = 0;

    private Direct3D.Texture texturePrev = null;
    private Direct3D.Texture textureCurrent = null;
    private Direct3D.Texture textureNext = null;

    private int wPrev = 0;
    private int wCurrent = 0;
    private int wNext = 0;
    private int hPrev = 0;
    private int hCurrent = 0;
    private int hNext = 0;
    #endregion

    #region ctor
    public PicturePreview()
    {
    }
    #endregion

    #region public members
    public void DoModal(int parentID)
    {
      files = new string[lstFiles.Count];
      lstFiles.CopyTo(files);

      // Load Textures
      textureCurrent = Picture.Load(files[index], 0, 0, 0, true, true, out wCurrent, out hCurrent);
      if (index > 0)
      {
        texturePrev = Picture.Load(files[index - 1], 0, 0, 0, true, true, out wPrev, out hPrev);
      }
      if (index < files.Length - 1)
      {
        textureNext = Picture.Load(files[index + 1], 0, 0, 0, true, true, out wNext, out hNext);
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

    public void SetPath(string path)
    {
      this.path = path;

      lstFiles = new ArrayList();
      string[] files = null;

      foreach (string s in Constants.ViewerExtensions.PicturePreviewExtensions)
      {
        files = System.IO.Directory.GetFiles(path, "*" + s);

        foreach (string f in files)
        {
          lstFiles.Add(f);
        }
      }

      index = 0;
    }

    public void SetFilename(string file)
    {
      if (lstFiles == null)
      {
        index = -1;
      }
      else
      {
        index = 0;
        foreach (string s in lstFiles)
        {
          if (GetFilename(s).Trim().Equals(file.Trim()))
          {
            return;
          }

          index++;
        }
      }

      if (index == lstFiles.Count)
      {
        index = 0;
      }
    }
    #endregion

    #region Util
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
    #endregion

    #region ISetupForm members
    /// <summary>
    /// Returns the name of the plugin which is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string PluginName()
    {
      return "Picture Viewer";
    }

    /// <summary>
    /// Returns the description of the plugin is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string Description()
    {
      return "Picture Viewer used by File Explorer";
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
      return Constants.WindowIDs.PICTUREVIEWER;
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
      get { return Constants.WindowIDs.PICTUREVIEWER; }
      set { base.GetID = value; }
    }

    public override bool Init()
    {
      System.IO.StreamWriter w = System.IO.File.CreateText(GUIGraphicsContext.Skin + "\\explorer_picturepreview.xml");
      w.WriteLine("<window>");
      w.WriteLine("<id>557315</id>");
      w.WriteLine("<defaultcontrol>2</defaultcontrol>");
      w.WriteLine("<allowoverlay>no</allowoverlay>");
      w.WriteLine("<controls>");
      w.WriteLine("<control>");
      w.WriteLine("<description>BackGround</description>");
      w.WriteLine("<type>image</type>");
      w.WriteLine("<id>3</id>");
      w.WriteLine("<posX>0</posX>");
      w.WriteLine("<posY>0</posY>");
      w.WriteLine("<width>720</width>");
      w.WriteLine("<height>576</height>");
      w.WriteLine("<texture>background.png</texture>");
      w.WriteLine("</control>");
      w.WriteLine("<control>");
      w.WriteLine("<description>prev</description>");
      w.WriteLine("<type>button</type>");
      w.WriteLine("<id>1</id>");
      w.WriteLine("<posX>1</posX>");
      w.WriteLine("<posY>1</posY>");
      w.WriteLine("<label>Previous</label>");
      w.WriteLine("<onleft>1</onleft>");
      w.WriteLine("<onright>2</onright>");
      w.WriteLine("<onup>1</onup>");
      w.WriteLine("<ondown>3</ondown>");
      w.WriteLine("</control>");
      w.WriteLine("<control>");
      w.WriteLine("<description>next</description>");
      w.WriteLine("<type>button</type>");
      w.WriteLine("<id>2</id>");
      w.WriteLine("<posX>250</posX>");
      w.WriteLine("<posY>1</posY>");
      w.WriteLine("<label>Next</label>");
      w.WriteLine("<onleft>1</onleft>");
      w.WriteLine("<onright>2</onright>");
      w.WriteLine("<onup>2</onup>");
      w.WriteLine("<ondown>4</ondown>");
      w.WriteLine("</control>");
      w.WriteLine("</controls>");
      w.WriteLine("</window>");
      w.Close();

      return Load(GUIGraphicsContext.Skin + "\\explorer_picturepreview.xml");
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

      if (textureCurrent != null)
      {
        Picture.RenderImage(textureCurrent, 0, 0, 1, 1, wCurrent, hCurrent, 0, 0, true);
      }
    }
    #endregion
  }
}
