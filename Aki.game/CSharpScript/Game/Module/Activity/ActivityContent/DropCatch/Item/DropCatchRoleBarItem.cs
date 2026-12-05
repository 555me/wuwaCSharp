using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchRoleBarItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
	}

	public override UniTask RefreshAsync(int data, bool isSelected, int gridIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
