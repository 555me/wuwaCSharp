using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteRingMatchTapItem : CommonQteItemBase<CommonQteSingleClickContext>
{
	private enum EChildType
	{
		PrefabItem,
		HitZoneItem,
		SuccessItem,
		FailItem,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteRingMatchTapItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteRingMatchTapItem commonQteRingMatchTapItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				if (!Info.Instance.IsInTouch())
				{
					commonQteRingMatchTapItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteRingMatchTapItem.GetItem(4);
					if (item != null)
					{
						UniTask val2 = commonQteRingMatchTapItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_009b;
					}
				}
				goto end_IL_000e;
				IL_009b:
				val.GetResult();
				end_IL_000e:;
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

	private const string OPPORTUNITY_SEQUENCE = "Opportunity";

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUIButtonComponent? PrefabItem;

	private float WindowStart = 0.7f;

	private float WindowEnd = 0.9f;

	private InputMultiKeyItem? KeyItem;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		PrefabItem = GetButton(0);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		UUIButtonComponent? prefabItem = PrefabItem;
		if (prefabItem != null)
		{
			prefabItem.OnPointDownCallBack.Bind((Action)(() =>
			{
				OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
			}));
		}
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UUIButtonComponent? prefabItem = PrefabItem;
		if (prefabItem != null)
		{
			((FScriptDelegate)prefabItem.OnPointDownCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
	}

	protected override void OnRefreshActionUi(string action)
	{
		KeyItem?.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
		{
			ActionOrAxisName = action
		});
		KeyItem?.Show();
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteSingleClickContext;
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		SCommonQte_SingleClick sCommonQte_SingleClick = uiConfig as SCommonQte_SingleClick;
		if ((UnrealScriptStructProxy)(object)sCommonQte_SingleClick != (UnrealScriptStructProxy)null)
		{
			WindowStart = sCommonQte_SingleClick.ProgressResponseStart;
			WindowEnd = sCommonQte_SingleClick.ProgressResponseEnd;
		}
	}

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		if (IsQteInteractive && !IsMobile)
		{
			KeyItem?.Show();
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
			if (!IsQteEnd && CommonQteContext != null)
			{
				IsQteStart = true;
				IsQteInteractive = true;
				float? playRate = ((CommonQteContext.Duration > 0f) ? new float?(1f / CommonQteContext.Duration * 1000f) : ((float?)null));
				LevelSequencePlayer?.PlayLevelSequenceByName("Opportunity", blockClick: false, playRate);
				if (!IsMobile)
				{
					KeyItem?.Show();
				}
			}
			break;
		case "Success":
		case "Fail":
		case "Close":
			Destroy();
			break;
		}
	}

	protected override void OnInputPress()
	{
		CommonQteSingleClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			float duration = CommonQteContext.Duration;
			float num = ((duration > 0f) ? (CommonQteContext.PassTime / duration) : 0f);
			if (num >= WindowStart && num <= WindowEnd)
			{
				CommonQteContext.Response();
			}
			else
			{
				CommonQteContext.QteFail();
			}
		}
	}

	protected override void OnHandleQteEnd()
	{
		KeyItem?.Hide();
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.StopSequenceByKey("Opportunity");
		CommonQteSingleClickContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsSuccess())
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Success");
		}
		else
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Fail");
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_SingleClick sCommonQte_SingleClick = CommonQteContext.GetUiConfig() as SCommonQte_SingleClick;
		if ((UnrealScriptStructProxy)(object)sCommonQte_SingleClick != (UnrealScriptStructProxy)null)
		{
			SCommonQteButton uIConfig = sCommonQte_SingleClick.UIConfig;
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorAlign(uIConfig.AnchorHAlign, uIConfig.AnchorVAlign);
			}
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetAnchorOffset(uIConfig.AnchorOffset);
			}
			UUIItem? rootItem3 = RootItem;
			if (rootItem3 != null)
			{
				FRotator anchorRotation = uIConfig.AnchorRotation;
				rootItem3.SetUIRelativeRotation(ref anchorRotation);
			}
			if (IsAttaching)
			{
				Reattach(CommonQteContext);
			}
		}
	}
}
