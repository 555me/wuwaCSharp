using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoSettingPanel : FightPhotoTabPanelBase
{
	private enum EComponents
	{
		Content,
		ItemDropDown,
		ItemSlider,
		ItemScroll
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeFightPhotoSetup_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoSettingPanel _003C_003E4__this;

		private UUIItem _003CitemDropDown_003E5__2;

		private UUIItem _003CitemSlider_003E5__3;

		private UUIItem _003CitemScroll_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Invalid comparison between Unknown and I4
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoSettingPanel fightPhotoSettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0181;
				}
				IReadOnlyList<FightPhotoSetup> allFightPhotoSetupConfig = PhotographConfig.Instance.GetAllFightPhotoSetupConfig();
				if (allFightPhotoSetupConfig != null)
				{
					List<FightPhotoSetup> list = new List<FightPhotoSetup>(allFightPhotoSetupConfig);
					list.Sort((FightPhotoSetup a, FightPhotoSetup b) => a.SortId - b.SortId);
					UUIItem item = fightPhotoSettingPanel.GetItem(0);
					_003CitemDropDown_003E5__2 = fightPhotoSettingPanel.GetItem(1);
					_003CitemSlider_003E5__3 = fightPhotoSettingPanel.GetItem(2);
					_003CitemScroll_003E5__4 = fightPhotoSettingPanel.GetItem(3);
					_003CitemDropDown_003E5__2.SetUIActive(true);
					_003CitemSlider_003E5__3.SetUIActive(true);
					_003CitemScroll_003E5__4.SetUIActive(true);
					List<UniTask> list2 = new List<UniTask>();
					bool flag = (int)Info.Instance.PlatformType == 8;
					List<FightPhotoSetup>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FightPhotoSetup current = enumerator.Current;
							if (!flag || current.IsShowInPS5)
							{
								list2.Add(fightPhotoSettingPanel.NewSetupItem(current.Id, current.UiType, item, _003CitemDropDown_003E5__2, _003CitemSlider_003E5__3, _003CitemScroll_003E5__4));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeFightPhotoSetup_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0181;
				}
				goto end_IL_000e;
				IL_0181:
				val.GetResult();
				_003CitemDropDown_003E5__2.SetUIActive(false);
				_003CitemSlider_003E5__3.SetUIActive(false);
				_003CitemScroll_003E5__4.SetUIActive(false);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemDropDown_003E5__2 = null;
				_003CitemSlider_003E5__3 = null;
				_003CitemScroll_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemDropDown_003E5__2 = null;
			_003CitemSlider_003E5__3 = null;
			_003CitemScroll_003E5__4 = null;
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
	private struct _003CNewSetupItem_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int uiType;

		public UUIItem itemDropDown;

		public UUIItem contentItem;

		public UUIItem itemSlider;

		public UUIItem itemScroll;

		public int configId;

		public FightPhotoSettingPanel _003C_003E4__this;

		private FightPhotoSetupBase _003CsetupItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoSettingPanel fightPhotoSettingPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				AActor actor2;
				AActor actor3;
				switch (num)
				{
				default:
				{
					_003CsetupItem_003E5__2 = null;
					switch (uiType)
					{
					case 1:
						break;
					case 0:
						goto IL_00db;
					case 2:
						goto IL_0173;
					default:
						goto end_IL_000f;
					}
					AActor actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)itemDropDown).GetOwner(), (USceneComponent?)(object)contentItem);
					_003CsetupItem_003E5__2 = new FightPhotoDropDownItem();
					val2 = _003CsetupItem_003E5__2.CreateThenShowByActorAsync(actor);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSetupItem_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0167;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ff;
					}
					IL_0173:
					actor2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)itemScroll).GetOwner(), (USceneComponent?)(object)contentItem);
					_003CsetupItem_003E5__2 = new FightPhotoScrollItem();
					val2 = _003CsetupItem_003E5__2.CreateThenShowByActorAsync(actor2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSetupItem_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_01ff;
					IL_0167:
					val.GetResult();
					break;
					IL_01ff:
					val.GetResult();
					break;
					IL_00db:
					actor3 = LguiUtil.Instance.DuplicateActor(((UActorComponent)itemSlider).GetOwner(), (USceneComponent?)(object)contentItem);
					_003CsetupItem_003E5__2 = new FightPhotoSliderItem();
					val2 = _003CsetupItem_003E5__2.CreateThenShowByActorAsync(actor3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewSetupItem_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0167;
					IL_00cf:
					val.GetResult();
					break;
					end_IL_000f:
					break;
				}
				if (_003CsetupItem_003E5__2 != null)
				{
					_003CsetupItem_003E5__2.Initialize(configId);
					fightPhotoSettingPanel.SetupItemMap.Add(configId, _003CsetupItem_003E5__2);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsetupItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsetupItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoSettingPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoSettingPanel fightPhotoSettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = fightPhotoSettingPanel.InitializeFightPhotoSetup();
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

	private readonly Dictionary<int, FightPhotoSetupBase> SetupItemMap = new Dictionary<int, FightPhotoSetupBase>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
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

	[AsyncStateMachine(typeof(_003CInitializeFightPhotoSetup_003Ed__4))]
	private UniTask InitializeFightPhotoSetup()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeFightPhotoSetup_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeFightPhotoSetup_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewSetupItem_003Ed__5))]
	private UniTask NewSetupItem(int configId, int uiType, UUIItem contentItem, UUIItem itemDropDown, UUIItem itemSlider, UUIItem itemScroll)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CNewSetupItem_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.configId = configId;
		obj.uiType = uiType;
		obj.contentItem = contentItem;
		obj.itemDropDown = itemDropDown;
		obj.itemSlider = itemSlider;
		obj.itemScroll = itemScroll;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewSetupItem_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		foreach (FightPhotoSetupBase value in SetupItemMap.Values)
		{
			value.Destroy();
		}
		SetupItemMap.Clear();
	}
}
