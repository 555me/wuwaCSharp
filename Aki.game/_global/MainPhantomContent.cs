using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MainPhantomContent : GridProxyAbstract<IMainPhantomItemData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainPhantomContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainPhantomContent mainPhantomContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mainPhantomContent.VisionMainFetterSuitItem = new VisionMainFetterSuitItem(mainPhantomContent.GetItem(4));
					UniTask val = mainPhantomContent.VisionMainFetterSuitItem.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private IMainPhantomItemData? CurrentData;

	private VisionMainFetterSuitItem? VisionMainFetterSuitItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTogOption)) };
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

	protected override void OnStart()
	{
		GetItem(5).SetUIActive(false);
		GetItem(4).SetUIActive(true);
	}

	private void OnClickTogOption(EToggleState toggleState)
	{
		if (CurrentData != null && CurrentData.OnMainPhantomCallBack != null)
		{
			CurrentData.OnMainPhantomCallBack(CurrentData);
		}
	}

	public override void Refresh(IMainPhantomItemData data, bool isSelected, int gridIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(data.Info.GetMonsterId());
		MonsterInfoConfig instance = MonsterInfoConfig.Instance;
		CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
		Nullable monsterInfoConfig = instance.GetMonsterInfoConfig(value.MonsterInfoId);
		if (monsterInfoConfig.HasValue)
		{
			MonsterInfo value2 = monsterInfoConfig.Value;
			SetTextureByPath(value2.Icon, GetTexture(1));
			value2 = monsterInfoConfig.Value;
			string name = value2.Name;
			GetText(2).ShowTextNew(name);
		}
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data.Info.GetFetterGroupId());
		VisionMainFetterSuitItem?.Refresh(fetterGroupById, isSelected: false, 0);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.Info.GetUsageText(), true);
		}
		bool flag = false;
		VisionMainSelectPhantomData currentSelectMainPhantom = data.CurrentSelectMainPhantom;
		if (currentSelectMainPhantom != null && currentSelectMainPhantom.MonsterId == data.Info.GetMonsterId() && currentSelectMainPhantom.FetterGroupId == data.Info.GetFetterGroupId())
		{
			flag = true;
		}
		GetExtendToggle(0).SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
	}
}
