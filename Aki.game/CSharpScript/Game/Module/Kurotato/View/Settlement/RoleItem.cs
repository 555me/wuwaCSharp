using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Skin;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

internal class RoleItem : SyncGridProxyAbstract<int>
{
	private class ERoleComps
	{
		public const int Btn = 0;

		public const int TextureRole = 1;

		public const int TextName = 2;
	}

	public int Data;

	public Action<int> OnClickCb;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
	}

	public override void Refresh(int data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		KurotatoCharacter value = KurotatoConfig.Instance.GetCharacterById(data).Value;
		RoleDataBase roleDataByKurotatoRoleId = KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(data);
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(roleDataByKurotatoRoleId.GetRoleSkinId()).Value;
		SetTextureByPath(value2.RoleHeadIconLarge, GetTexture(1));
		GetText(2).ShowTextNew(value.Name);
	}

	private void OnClickBtn()
	{
		OnClickCb?.Invoke(Data);
	}
}
