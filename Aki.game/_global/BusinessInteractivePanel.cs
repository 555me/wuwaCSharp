using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessInteractivePanel : UiPanelBase
{
	private static class EInteractiveItem
	{
		public const int Button = 0;

		public const int Icon = 1;

		public const int IconTransition = 2;

		public const int Content = 3;

		public const int CostItem = 4;
	}

	protected class InteractiveItem : GridProxyAbstract<RoleDevelopCurve>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public InteractiveItem _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0074: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				InteractiveItem interactiveItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						interactiveItem.CostItem = new CommonCostItem();
						UniTask val = interactiveItem.CostItem.CreateThenShowByActorAsync(((UActorComponent)interactiveItem.GetItem(4)).GetOwner());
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

		private Action<RoleDevelopCurve>? ButtonFunction;

		private RoleDevelopCurve Data;

		private CommonCostItem CostItem;

		protected override void OnRegisterComponent()
		{
			ComponentRegisterInfos = new List<(int, Type)>
			{
				(0, typeof(UUIButtonComponent)),
				(1, typeof(UUITexture)),
				(2, typeof(UUITextureTransitionComponent)),
				(3, typeof(UUIText)),
				(4, typeof(UUIItem))
			};
			BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButton)) };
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

		private void OnButton()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			ButtonFunction?.Invoke(Data);
		}

		public override void Refresh(RoleDevelopCurve data, bool isSelected, int gridIndex)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			Data = data;
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.TrainContent);
			int wishItemId = BusinessConfig.Instance.GetWishItemId();
			CostItem.UpdateItem(wishItemId, data.WishConsume);
			CostItem.RefreshCountEnableState();
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
			RoleDevelopType roleDevelopTypeById = BusinessConfig.Instance.GetRoleDevelopTypeById(data.TrainType);
			SetTextureByPath(roleDevelopTypeById.Icon, GetTexture(1), null, (bool _) =>
			{
				GetUiTextureTransitionComponent(2).SetAllStateTexture(((UUITextureBase)GetTexture(1)).GetTexture());
			});
		}

		public void SetButtonFunction(Action<RoleDevelopCurve> callback)
		{
			ButtonFunction = callback;
		}
	}

	private static class EComponentDefine
	{
		public const int Name = 0;

		public const int CharacterListItem = 1;

		public const int Level = 2;

		public const int InteractiveLayout = 3;

		public const int InteractiveItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessInteractivePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessInteractivePanel businessInteractivePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessInteractivePanel.RoleId = businessInteractivePanel.Vc.SelectedRoleId;
					UniTask val = businessInteractivePanel.Refresh();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__9>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessInteractivePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessInteractivePanel businessInteractivePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = businessInteractivePanel.GetLayoutBase(3);
					Func<InteractiveItem> gridProxyCreateFunction = businessInteractivePanel.InitInteractiveItem;
					AActor owner = ((UActorComponent)businessInteractivePanel.GetItem(4)).GetOwner();
					businessInteractivePanel.InteractiveLayout = new GenericLayout<InteractiveItem, RoleDevelopCurve>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					businessInteractivePanel.CharacterListModule = new CharacterListModule<CharacterItem>(businessInteractivePanel.InitCharacterItem);
					UniTask val = businessInteractivePanel.CharacterListModule.CreateThenShowByActorAsync(((UActorComponent)businessInteractivePanel.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessInteractivePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessInteractivePanel businessInteractivePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(businessInteractivePanel.RoleId);
					EditTeamData editTeamDataById = MoonChasingBusinessModel.Instance.GetEditTeamDataById(businessInteractivePanel.RoleId);
					LguiUtil.Instance.SetLocalTextNew(businessInteractivePanel.GetText(0), entrustRoleById.Name);
					UUIText? text = businessInteractivePanel.GetText(2);
					if (text != null)
					{
						text.SetText(editTeamDataById.Level.ToString(), true);
					}
					IReadOnlyList<RoleDevelopCurve> roleDevelopCurveByGroupId = BusinessConfig.Instance.GetRoleDevelopCurveByGroupId(entrustRoleById.ExPropertyCurve);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						businessInteractivePanel.InteractiveLayout.RefreshByDataAsync(roleDevelopCurveByGroupId),
						businessInteractivePanel.CharacterListModule.RefreshByDataAsync(editTeamDataById.GetCharacterDataList())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__15>(ref val2, ref this);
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

	protected int RoleId;

	protected CharacterListModule<CharacterItem> CharacterListModule;

	protected GenericLayout<InteractiveItem, RoleDevelopCurve> InteractiveLayout;

	private BusinessHelperViewController? Vc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUILayoutBase)),
			(4, typeof(UUIItem))
		};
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

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__9))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIItem guideUiItem = GetGuideUiItem("1");
		if (guideUiItem != null)
		{
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		return null;
	}

	private void OnInteractiveToggle(RoleDevelopCurve data)
	{
		if (MoonChasingModel.Instance.GetWishValue() < data.WishConsume)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingRoleCostNotEnough);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				MoonChasingController.Instance.OpenBusinessMainView();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			MoonChasingController.Instance.RoleTrainRequest(RoleId, data.TrainType);
		}
	}

	private InteractiveItem InitInteractiveItem()
	{
		InteractiveItem interactiveItem = new InteractiveItem();
		interactiveItem.SetButtonFunction(OnInteractiveToggle);
		return interactiveItem;
	}

	private CharacterItem InitCharacterItem()
	{
		return new CharacterItem();
	}

	public void RegisterViewController(BusinessHelperViewController vc)
	{
		Vc = vc;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__15))]
	public UniTask Refresh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
