using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TipsWeaponItem : UiPanelBase
{
	private enum ETipsWeaponItemDefine
	{
		DescribeText = 8,
		ResonanceLevelText = 0,
		ResonanceDescribeText = 7,
		SkillNameText = 1,
		PanelStar = 3,
		WeaponLevelText = 2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TipsWeaponItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TipsWeaponItem tipsWeaponItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					tipsWeaponItem.StarItemList = new List<CSharpScript.Game.Module.RoleUi.StarItem>();
					List<UniTask> list = new List<UniTask>();
					TArray<UUIItem> attachUIChildren = tipsWeaponItem.GetItem(3).GetAttachUIChildren();
					for (int i = 0; i < attachUIChildren.Num(); i++)
					{
						UUIItem val = attachUIChildren.Get(i);
						CSharpScript.Game.Module.RoleUi.StarItem starItem = new CSharpScript.Game.Module.RoleUi.StarItem();
						list.Add(starItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
						tipsWeaponItem.StarItemList.Add(starItem);
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private List<CSharpScript.Game.Module.RoleUi.StarItem>? StarItemList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(8, typeof(UUIText)),
			(0, typeof(UUIText)),
			(7, typeof(UUIText)),
			(1, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateItem(WeaponConf weaponConfig, int resonanceLevel, string descriptionText)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalText(GetText(0), "WeaponResonanceItemLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(resonanceLevel));
		Nullable weaponResonanceConfig = WeaponConfig.Instance.GetWeaponResonanceConfig(weaponConfig.ResonId, resonanceLevel);
		GetText(8).SetText(descriptionText, true);
		if (weaponResonanceConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			WeaponReson value = weaponResonanceConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
		string[] weaponConfigDescParams = WeaponModel.Instance.GetWeaponConfigDescParams(weaponConfig, resonanceLevel);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), weaponConfig.Desc, weaponConfigDescParams);
		Nullable weaponBreach = WeaponConfig.Instance.GetWeaponBreach(weaponConfig.BreachId, 0);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(2);
		object[] array = new object[2] { 1, null };
		WeaponBreach value2 = weaponBreach.Value;
		array[1] = value2.LevelLimit;
		instance2.SetLocalText(text2, "ShopWeaponLevelText", new _003C_003Ez__ReadOnlyArray<object>(array));
		UiComponentUtil.SetStarActiveNew(StarItemList.ToArray(), 0, null, showNextStar: false);
	}
}
