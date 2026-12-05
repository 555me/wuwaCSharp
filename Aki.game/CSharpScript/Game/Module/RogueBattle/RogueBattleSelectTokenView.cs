using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSelectTokenView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleSelectTokenView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleSelectTokenView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0191;
				}
				CS_0024_003C_003E8__locals14.TokenLayout = new GenericLayout<RogueBattleTokenItem, RogueResGainData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals14.GetHorizontalLayout(2), CS_0024_003C_003E8__locals14.CreateTokenItem);
				int incId = (int)CS_0024_003C_003E8__locals14.OpenParam;
				MapRogueOpSelectView mapRogueOpSelectView = (MapRogueOpSelectView)MapRogueModel.Instance.GetOpData(incId);
				mapRogueOpSelectView.CloseViewFunc = () =>
				{
					CS_0024_003C_003E8__locals14.CloseMe();
				};
				mapRogueOpSelectView.UpdateViewFunc = CS_0024_003C_003E8__locals14.RefreshTokenLayout;
				SelectViewOp selectViewOp = mapRogueOpSelectView.Data.SelectViewOp;
				RogueResOption val2 = ((selectViewOp != null) ? selectViewOp.RogueResOption : null);
				if (val2 != null)
				{
					CS_0024_003C_003E8__locals14.CaptionComponent = new RogueBattleTopPanel();
					CS_0024_003C_003E8__locals14.CaptionComponent.ClickDetailCallback = CS_0024_003C_003E8__locals14.OnClickDetail;
					((ULGUIBehaviour)CS_0024_003C_003E8__locals14.GetButton(6)).RootUIComp.Get().SetUIActive(false);
					UniTask val3 = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals14.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals14.TokenLayout.RefreshByDataAsync((IReadOnlyList<RogueResGainData>)val2.RogueResGainDatas)
					});
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0191;
				}
				Log.Instance.Error((ELogModule)218, (ELogAuthor)35, "没有肉鸽界面数据!, RogueBattleSelectTokenView", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0191:
				val.GetResult();
				CS_0024_003C_003E8__locals14.CaptionComponent.SetCloseBtnActive(isActive: false);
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

	private GenericLayout<RogueBattleTokenItem, RogueResGainData>? TokenLayout;

	private RogueBattleTopPanel? CaptionComponent;

	public RogueBattleSelectTokenView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnBtnConfirm)),
			(6, new Action(OnBtnRefresh))
		};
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

	private void RefreshTokenLayout()
	{
		SelectViewOp selectViewOp = ((MapRogueOpSelectView)MapRogueModel.Instance.GetOpData((int)OpenParam)).Data.SelectViewOp;
		object obj;
		if (selectViewOp == null)
		{
			obj = null;
		}
		else
		{
			RogueResOption rogueResOption = selectViewOp.RogueResOption;
			obj = ((rogueResOption != null) ? rogueResOption.RogueResGainDatas : null);
		}
		RepeatedField<RogueResGainData> val = (RepeatedField<RogueResGainData>)obj;
		if (val != null)
		{
			TokenLayout?.RefreshByData((IReadOnlyList<RogueResGainData>)val);
		}
	}

	private void OnBtnConfirm()
	{
		int selectedGridIndex = TokenLayout.GetSelectedGridIndex();
		if (selectedGridIndex >= 0)
		{
			((MapRogueOpSelectView)MapRogueModel.Instance.GetOpData((int)OpenParam)).Select(selectedGridIndex);
		}
	}

	private void OnBtnRefresh()
	{
	}

	private void OnClickDetail()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueBattleSummary);
	}

	private RogueBattleTokenItem CreateTokenItem()
	{
		return new RogueBattleTokenItem
		{
			OnClickHandle = OnSelectToken
		};
	}

	private void OnSelectToken(int? index)
	{
		if (!index.HasValue)
		{
			TokenLayout?.DeselectCurrentGridProxy();
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(false);
		}
		else
		{
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(true);
			TokenLayout?.SelectGridProxy(index.Value);
		}
		EventSystem.Instance.Emit(EEventName.RogueBattleSelectOptionPreview);
	}
}
