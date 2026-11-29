using System;
using System.Collections.Generic;

public class PhotoJoystickOwnerController
{
	[StaticVariableRuleIgnore]
	private static readonly HashSet<string> NavGroupNameSet = new HashSet<string> { "Group1", "Group2", "GroupFilter", "GroupSlider" };

	public Action<EPhotoJoystickOwner, EPhotoJoystickOwner>? OnOwnerChanged;

	private bool LastFocusInNavGroup;

	private TsUiNavigationBehaviorListener? OccupyPrevFocusListener;

	public EPhotoJoystickOwner Current { get; private set; }

	public bool Request(EPhotoJoystickOwner next, bool occupyNavigationFocus = false)
	{
		if (Current == next)
		{
			return true;
		}
		if (!CanEnter(next))
		{
			return false;
		}
		EPhotoJoystickOwner current = Current;
		Current = next;
		if (occupyNavigationFocus && current == EPhotoJoystickOwner.Navigation)
		{
			OccupyPrevFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
			UiNavigationNewController.Instance.SwitchNavigationFocus(null);
			LastFocusInNavGroup = IsFocusInNavGroup();
		}
		OnOwnerChanged?.Invoke(current, next);
		return true;
	}

	public void Release(EPhotoJoystickOwner from)
	{
		if (Current == from)
		{
			Request(EPhotoJoystickOwner.CameraMove);
			RestoreOccupyPrevFocus();
		}
	}

	private void RestoreOccupyPrevFocus()
	{
		if (OccupyPrevFocusListener != null)
		{
			TsUiNavigationBehaviorListener occupyPrevFocusListener = OccupyPrevFocusListener;
			OccupyPrevFocusListener = null;
			UiNavigationNewController.Instance.SwitchNavigationFocus(occupyPrevFocusListener);
			LastFocusInNavGroup = IsFocusInNavGroup();
		}
	}

	public void OnNavigationFocusChanged()
	{
		bool flag = IsFocusInNavGroup();
		if (flag != LastFocusInNavGroup)
		{
			LastFocusInNavGroup = flag;
			if (flag)
			{
				Request(EPhotoJoystickOwner.Navigation);
			}
			else
			{
				Release(EPhotoJoystickOwner.Navigation);
			}
		}
	}

	public void InitNavigationFocusState()
	{
		LastFocusInNavGroup = IsFocusInNavGroup();
	}

	public static bool IsFocusInNavGroup()
	{
		string text = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GetNavigationGroup()?.GroupName;
		if (text != null)
		{
			return NavGroupNameSet.Contains(text);
		}
		return false;
	}

	private bool CanEnter(EPhotoJoystickOwner next)
	{
		return next switch
		{
			EPhotoJoystickOwner.Sticker => Current != EPhotoJoystickOwner.Cursor, 
			EPhotoJoystickOwner.Cursor => Current != EPhotoJoystickOwner.Navigation, 
			_ => true, 
		};
	}
}
