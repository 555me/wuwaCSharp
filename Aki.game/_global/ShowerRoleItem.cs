using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShowerRoleItem : UiPanelBase
{
	private class EShowerRoleItemDefine
	{
		public const int Toggle = 0;

		public const int EmptyTexture = 1;

		public const int RoleIconTexture = 2;

		public const int BathNumPanel = 3;

		public const int BathNumText = 4;
	}

	private int PosIndex = -1;

	private Action<int>? PosChangeCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public void RefreshRoleInfo(int curSelectPosIndex, RoleInstance? roleInstance)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (PosIndex < 0)
		{
			Log.Instance.Error((ELogModule)270, (ELogAuthor)79, "位置信息错误", new ReadOnlySpan<(string, object)>(("pos", (object)PosIndex)));
			return;
		}
		bool flag = roleInstance != null;
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
		if (flag)
		{
			int roleSkinId = roleInstance.GetRoleSkinId();
			RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
			string roleHeadIconCircle = value.RoleHeadIconCircle;
			SetRoleSkinIcon(roleHeadIconCircle, GetTexture(2), roleSkinId, null, (bool _) =>
			{
				UUITexture? texture3 = GetTexture(2);
				if (texture3 != null)
				{
					((UUIItem)texture3).SetUIActive(true);
				}
			});
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText((PosIndex + 1).ToString(), true);
		}
		if (PosIndex == curSelectPosIndex)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public bool SetPos(int posIndex, WorldEntity? entity)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			return false;
		}
		PosIndex = posIndex;
		FVectorDouble actorLocation = ((Entity)entity).GetComponent<BaseActorComponent>().ActorLocation;
		Vector2D val = new Vector2D();
		if (HudUnitUtils.PositionUtil.ProjectWorldToScreen(actorLocation, val))
		{
			RootItem.SetAnchorOffset(val.ToUeVector2D(false));
			return true;
		}
		return false;
	}

	public void BindPosChangeCallback(Action<int> callback)
	{
		PosChangeCallback = callback;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (PosChangeCallback != null)
		{
			PosChangeCallback(PosIndex);
		}
	}
}
