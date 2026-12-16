/* Setup.cs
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
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using MediaPortal.GUI.Library;
using MediaPortal.Profile;
using MediaPortal.Configuration;
//          string filename = String.Format(Config.GetFile(Config.Dir.Database, "card_{0}.xml"), CaptureCard.FriendlyName);
//        using (MediaPortal.Profile.Settings xmlwriter = new MediaPortal.Profile.Settings(filename))


namespace FileExplorer
{
  /// <summary>
  /// Description of Setup.
  /// </summary>
  [PluginIcons("FileExplorer.file_explorer.png", "FileExplorer.file_explorerDisabled.png")]
  public partial class Setup : ISetupForm, IShowPlugin
  {
    #region ctor
    public Setup()
    {
      //
      // The InitializeComponent() call is required for Windows Forms designer support.
      //
      InitializeComponent();

      //
      // Add constructor code after the InitializeComponent() call.
      //

      //			this.Text = Constants.PlugInInfo.NAME + " Setup";
      this.Text = Constants.PlugInInfo.SETUPFORMNAME;

      for (int i = 0; i < Constants.SetupForm.valueDescriptions.Length; i++)
      {
        lstOptions.Items.Add(Constants.SetupForm.valueDescriptions[i]);
      }

      this.labelLeft.Text = Constants.SetupForm.DEFAULTFOLDERLEFT;
      this.labelRight.Text = Constants.SetupForm.DEFAULTFOLDERRIGHT;
      this.btnBrowseLeftMenu.Text = "&" + Constants.SetupForm.BROWSE;
      this.btnBrowseRightMenu.Text = "&" + Constants.SetupForm.BROWSE;
      this.btnApply.Text = "&" + Constants.SetupForm.APPLY;
      this.btnCancel.Text = "&" + Constants.SetupForm.CANCEL;
    }
    #endregion

    #region ISetupForm members
    /// <summary>
    /// Returns the name of the plugin which is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string PluginName()
    {
        return "FileExplorer";
      //return Constants.PlugInInfo.NAME;
    }

    /// <summary>
    /// Returns the description of the plugin is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string Description()
    {
        return "File managing plugin";
      //return Constants.PlugInInfo.DESCRIPTION;
    }

    /// <summary>
    /// Returns the author of the plugin which is shown in the plugin menu
    /// </summary>
    /// <returns></returns>
    public string Author()
    {
        return "Andreas Groß, framug, SilentException, -ltb- (gfx)";
      //return Constants.PlugInInfo.AUTHOR;
    }

    /// <summary>
    /// show the setup dialog
    /// </summary>
    public void ShowPlugin()
    {
      LoadSettings();
      this.ShowDialog();
    }

    /// <summary>
    /// Indicates whether plugin can be enabled/disabled
    /// </summary>
    /// <returns></returns>
    public bool CanEnable()
    {
      return true;
    }

    /// <summary>
    /// get ID of windowplugin belonging to this setup
    /// </summary>
    /// <returns></returns>
    public int GetWindowId()
    {
      return Constants.WindowIDs.MAIN;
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
      return true;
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
      strButtonText = this.PluginName();
      strButtonImage = "button_file explorer.png";
      strButtonImageFocus = "buttonNF_file explorer.png";
      strPictureImage = String.Format("hover_{0}.png", "File Explorer"); ;

      return true;
    }
    #endregion

    #region IShowPlugin members
    public bool ShowDefaultHome()
    {
      return false;
    }
    #endregion

    #region Buttonevent handlers
    void BtnCancelClick(object sender, System.EventArgs e)
    {
      this.Close();
    }

    void BtnOKClick(object sender, System.EventArgs e)
    {
      SaveSettings();
      this.Close();
    }

    void BtnApplyClick(object sender, System.EventArgs e)
    {
      SaveSettings();
    }

    private void btnBrowseLeftMenu_Click(object sender, EventArgs e)
    {
      FolderBrowserDialog dlg = new FolderBrowserDialog();
      dlg.SelectedPath = this.textBoxFolderLeftMenu.Text;
      dlg.Description = this.labelLeft.Text;
      dlg.ShowNewFolderButton = true;
      if (dlg.ShowDialog(this) == DialogResult.OK)
      {
        this.textBoxFolderLeftMenu.Text = dlg.SelectedPath;
      }
    }

    private void btnBrowseRightMenu_Click(object sender, EventArgs e)
    {
      FolderBrowserDialog dlg = new FolderBrowserDialog();
      dlg.SelectedPath = this.textBoxFolderRightMenu.Text;
      dlg.Description = this.labelRight.Text;
      dlg.ShowNewFolderButton = true;
      if (dlg.ShowDialog(this) == DialogResult.OK)
      {
        this.textBoxFolderRightMenu.Text = dlg.SelectedPath;
      }
    }
    #endregion

    #region private members
    private void LoadSettings()
    {
      XmlConfig XmlConfig = new XmlConfig();
      bool b;

      for (int i = 0; i < Constants.SetupForm.valueNames.Length; i++)
      {
        b = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.valueNames[i], Constants.SetupForm.valueStandards[i]);
        lstOptions.SetItemChecked(i, b);
      }

      this.textBoxFolderLeftMenu.Text = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.DEFAULTFOLDERLEFT, String.Empty);
      this.textBoxFolderRightMenu.Text = XmlConfig.ReadXmlConfig("File Explorer", "explorer", Constants.SetupForm.DEFAULTFOLDERRIGHT, String.Empty);

      this.VarVersion.Text = Assembly.GetExecutingAssembly().GetName().Version.ToString();
      this.VarVersion.Text = this.VarVersion.Text.Substring(0, 5);
    }

    private void SaveSettings()
    {
      XmlConfig XmlConfig = new XmlConfig();

      for (int i = 0; i < Constants.SetupForm.valueNames.Length; i++)
      {
        XmlConfig.WriteXmlConfig("File Explorer", "explorer", Constants.SetupForm.valueNames[i], IsItemChecked(i));
      }

      XmlConfig.WriteXmlConfig("File Explorer", "explorer", Constants.SetupForm.DEFAULTFOLDERLEFT, this.textBoxFolderLeftMenu.Text);
      XmlConfig.WriteXmlConfig("File Explorer", "explorer", Constants.SetupForm.DEFAULTFOLDERRIGHT, this.textBoxFolderRightMenu.Text);
    }

    private bool IsItemChecked(int index)
    {
      for (int i = 0; i < lstOptions.CheckedIndices.Count; i++)
      {
        if (lstOptions.CheckedIndices[i] == index)
        {
          return true;
        }
      }

      return false;
    }
    #endregion

  }
}
