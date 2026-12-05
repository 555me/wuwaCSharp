using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleLinkUnlockView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleLinkUnlockView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleLinkUnlockView rogueBattleLinkUnlockView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattleLinkUnlockView.CaptionItem = new PopupCaptionItem();
					UniTask val = rogueBattleLinkUnlockView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)rogueBattleLinkUnlockView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				rogueBattleLinkUnlockView.CaptionItem.SetCloseBtnActive(state: false);
				rogueBattleLinkUnlockView.RefreshLinkInfo();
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

	private PopupCaptionItem? CaptionItem;

	private int CurrentIndex;

	public RogueBattleLinkUnlockView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickConfirm)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		if (UiViewSequence.HasSequenceNameInPlaying("Start"))
		{
			UiViewSequence.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
		}
	}

	protected void RefreshLinkInfo()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		MapRogueOpRoleBuffBondLinkId mapRogueOpRoleBuffBondLinkId = (MapRogueOpRoleBuffBondLinkId)MapRogueModel.Instance.GetOpData((int)OpenParam);
		if (mapRogueOpRoleBuffBondLinkId == null)
		{
			return;
		}
		RepeatedField<int> linkId = mapRogueOpRoleBuffBondLinkId.Data.RollBuffBondLinkIdOp.LinkId;
		if (linkId == null || CurrentIndex >= linkId.Count)
		{
			return;
		}
		int id = linkId[CurrentIndex];
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(id);
		if (!rogueResBond.HasValue)
		{
			return;
		}
		RogueResBond value = rogueResBond.Value;
		SetTextureShowUntilLoaded(value.Icon, GetTexture(3));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = rogueResBond.Value;
		instance.SetLocalTextNew(text, value.Name);
		RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(id);
		if (roleBondDataById != null)
		{
			int level = roleBondDataById.Level;
			value = rogueResBond.Value;
			string linkEffectDesc = value.GetLinkEffectDesc(level);
			value = rogueResBond.Value;
			string linkEffectDescParam = value.GetLinkEffectDescParam(level);
			if (linkEffectDesc != null && linkEffectDescParam != null)
			{
				string[] args = linkEffectDescParam.Split('#');
				LguiUtil.Instance.SetLocalTextNew(GetText(4), linkEffectDesc, args);
			}
		}
	}

	protected void OnClickConfirm()
	{
		MapRogueOpRoleBuffBondLinkId mapRogueOpRoleBuffBondLinkId = (MapRogueOpRoleBuffBondLinkId)MapRogueModel.Instance.GetOpData((int)OpenParam);
		if (mapRogueOpRoleBuffBondLinkId == null)
		{
			return;
		}
		RepeatedField<int> linkId = mapRogueOpRoleBuffBondLinkId.Data.RollBuffBondLinkIdOp.LinkId;
		if (linkId == null || CurrentIndex >= linkId.Count - 1)
		{
			MapRogueModel.Instance.ExecuteOpData((int)OpenParam);
			return;
		}
		CurrentIndex++;
		RefreshLinkInfo();
		if (UiViewSequence.HasSequenceNameInPlaying("Start"))
		{
			UiViewSequence.ReplaySequence("Start");
		}
		else
		{
			UiViewSequence.PlaySequence("Start");
		}
	}
}
