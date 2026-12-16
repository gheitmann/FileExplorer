/* File Explorer.cs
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
using MediaPortal.GUI.Library;
using MediaPortal.Profile;
using System.IO;
using MediaPortal.Configuration;

using Action = MediaPortal.GUI.Library.Action;

namespace FileExplorer
{
  /// <summary>
  /// Description of FileExplorer.
  /// </summary>
  public class FileExplorer : GUIWindow
  {
    #region static members
    private static string pathLeft = null;
    private static string pathRight = null;
    #endregion

    #region skin vars
    [SkinControlAttribute(11)]
    protected GUIButtonControl btnMenuLeft = null;
    [SkinControlAttribute(2)]
    protected GUIButtonControl btnMenuRight = null;
    [SkinControlAttribute(3)]
    protected GUIListControl lstLeft = null;
    [SkinControlAttribute(4)]
    protected GUIListControl lstRight = null;
    //[SkinControlAttribute(6)] protected GUILabelControl lblLeft = null;
    //[SkinControlAttribute(7)] protected GUILabelControl lblRight = null;
    //[SkinControlAttribute(9)] protected GUILabelControl lblDirLeft = null;
    //[SkinControlAttribute(10)] protected GUILabelControl lblDirRight = null;
    private int lblLeftID = 6;
    private int lblRightID = 7;
    private int lblDirLeftID = 9;
    private int lblDirRightID = 10;
    #endregion

    #region vars
    private DrivesView viewLeft = null;
    private DrivesView viewRight = null;
    #endregion

    #region ctor
    public FileExplorer()
    {
    }
    #endregion

    #region Overrides
    public override int GetID
    {
      get { return Constants.WindowIDs.MAIN; }
      set { base.GetID = value; }
    }

    public override bool Init()
    {
      return Load(GUIGraphicsContext.Skin + @"\File Explorer_main.xml");
    }

    public override void OnAction(Action action)
    {
      if (action.wID == Action.ActionType.ACTION_CONTEXT_MENU)
      {
        if (lstLeft.Focus)
        {
          viewLeft.ShowMenu();
        }
        else if (lstRight.Focus)
        {
          viewRight.ShowMenu();
        }
      }

      if (action.wID == Action.ActionType.REMOTE_0)
      {
        if (lstLeft.Focus)
        {
          viewLeft.Delete();
        }
        else if (lstRight.Focus)
        {
          viewRight.Delete();
        }
      }

      base.OnAction(action);
    }

    protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
    {
      if (controlId == lstLeft.GetID && actionType == Action.ActionType.ACTION_SELECT_ITEM) // some other events raise onClicked too for some reason
      {
        viewLeft.OnClick();
      }
      if (controlId == lstRight.GetID && actionType == Action.ActionType.ACTION_SELECT_ITEM) // some other events raise onClicked too for some reason
      {
        viewRight.OnClick();
      }
      base.OnClicked(controlId, control, actionType);
    }

    public override bool OnMessage(GUIMessage message)
    {
      if (message.Message == GUIMessage.MessageType.GUI_MSG_CLICKED)
      {
        base.OnMessage(message);
        /*
                if (lstLeft.GetID == message.SenderControlId)
        {
          viewLeft.OnClick();
        }
        else if (lstRight.GetID == message.SenderControlId)
        {
          viewRight.OnClick();
        }
                */
        if (btnMenuLeft.GetID == message.SenderControlId)
        {
          viewLeft.ShowMenu();
        }
        else if (btnMenuRight.GetID == message.SenderControlId)
        {
          viewRight.ShowMenu();
        }

        return true;
      }
      else if (message.Message == GUIMessage.MessageType.GUI_MSG_ITEM_FOCUS_CHANGED)
      {
        base.OnMessage(message);
        if (lstLeft.GetID == message.SenderControlId)
        {
          viewLeft.OnSelectionChanged();
        }
        else if (lstRight.GetID == message.SenderControlId)
        {
          viewRight.OnSelectionChanged();
        }

        return true;
      }

      return base.OnMessage(message);
    }

    protected override void OnPageLoad()
    {
      GUIPropertyManager.SetProperty("#currentmodule", "File Explorer");

      btnMenuLeft.Label = Constants.Skin.MENULEFT;
      btnMenuRight.Label = Constants.Skin.MENURIGHT;
      viewLeft = new DrivesView(this.GetID, Constants.ControlIDs.LISTBOX_LEFT, lblLeftID, lblDirLeftID);
      viewRight = new DrivesView(this.GetID, Constants.ControlIDs.LISTBOX_RIGHT, lblRightID, lblDirRightID);

      viewLeft.SecondView = viewRight;
      viewRight.SecondView = viewLeft;

      XmlConfig XmlConfig = new XmlConfig();

      viewLeft.ShowExtensions = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.valueNames[0], Constants.SetupForm.valueStandards[0]);
      viewLeft.DeleteFilesToTrashcan = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.valueNames[1], Constants.SetupForm.valueStandards[1]);
      viewLeft.ShowAllFiles = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.valueNames[2], Constants.SetupForm.valueStandards[2]);
      viewLeft.ShowSystemFiles = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.valueNames[3], Constants.SetupForm.valueStandards[3]);
      viewLeft.ShowSystemDirs = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.valueNames[4], Constants.SetupForm.valueStandards[4]);

      viewRight.ShowExtensions = viewLeft.ShowExtensions;
      viewRight.DeleteFilesToTrashcan = viewLeft.DeleteFilesToTrashcan;
      viewRight.ShowAllFiles = viewLeft.ShowAllFiles;
      viewRight.ShowSystemFiles = viewLeft.ShowSystemFiles;
      viewRight.ShowSystemDirs = viewLeft.ShowSystemDirs;

      if (pathLeft != null)
      {
        viewLeft.Path = pathLeft;
        viewRight.Path = pathRight;
        // The path property calls Update() automatically.
      }
      else
      {
        viewLeft.Update();
        viewRight.Update();
      }
    }

    protected override void OnPageDestroy(int new_WindowId)
    {
      pathLeft = viewLeft.Path;
      pathRight = viewRight.Path;

      base.OnPageDestroy(new_WindowId);
    }
    #endregion
  }
}
