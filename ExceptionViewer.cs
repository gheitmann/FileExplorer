/* ExceptionViewer.cs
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

namespace FileExplorer
{
  /// <summary>
  /// Description of ExceptionViewer.
  /// </summary>
  public class ExceptionViewer
  {
    public static void ShowException()
    {
      //			ShowDialog("Unknown exception!");
      ShowDialog(Constants.Exceptions.UNKNOWN);
    }

    public static void ShowException(Exception e)
    {
      Type t = e.GetType();

      if (t == typeof(System.UnauthorizedAccessException))
      {
        //				ShowDialog("Access denied!");
        ShowDialog(Constants.Exceptions.DENIED);
      }
      else if (t == typeof(System.NotSupportedException))
      {
        //				ShowDialog("You cannot compress/encrypt a file or directory", "on an non NTFS drive.");
        ShowDialog(Constants.Exceptions.COMPRESS1, Constants.Exceptions.COMPRESS2);
      }
      else if (t == typeof(System.IO.IOException))
      {
        //				ShowDialog("Cannot read/write drive, file or directory.");
        ShowDialog(Constants.Exceptions.CANTREAD1, Constants.Exceptions.CANTREAD2);
      }
      else
      {
        ShowException();
      }
    }

    public static void ShowDialog(string msg)
    {
      GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
      dlg.Reset();
      //          dlg.SetHeading("Exception");
      dlg.SetHeading(Constants.Exceptions.EXCEPTION);
      dlg.SetLine(2, msg);
      dlg.DoModal(GUIWindowManager.ActiveWindow);
    }

    public static void ShowDialog(string msg1, string msg2)
    {
      GUIDialogOK dlg = (GUIDialogOK)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_OK);
      dlg.Reset();
      //			dlg.SetHeading("Exception");
      dlg.SetHeading(Constants.Exceptions.EXCEPTION);
      dlg.SetLine(1, msg1);
      dlg.SetLine(2, msg2);
      dlg.DoModal(GUIWindowManager.ActiveWindow);
    }
  }
}
