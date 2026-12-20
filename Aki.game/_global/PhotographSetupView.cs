using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotographSetupView(UiViewInfo info) : UiViewBase(info)
{
	private enum ESetUpChildNode
	{
		TabSet,
		TabEmotion,
		TabMotion,
		LayoutContent,
		ItemExpressionSource,
		ItemOptionSetupSource,
		ItemValueSetupSource,
		ButtonBack,
		ItemExpressionDefault,
		TabFilter,
		ItemFilterSource,
		PanelAll,
		ScrollView,
		ItemDropDownSetupSource,
		ItemValueWithoutTitleSetupSource,
		RedDot,
		PanelHideOnly
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDefaultMotionItem_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		private PhotographExpressionItem _003CdefaultMotionItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CdefaultMotionItem_003E5__2 = new PhotographExpressionItem();
					UniTask val = _003CdefaultMotionItem_003E5__2.CreateByActorAsync(((UActorComponent)photographSetupView.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDefaultMotionItem_003Ed__44>(ref val2, ref this);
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
				_003CdefaultMotionItem_003E5__2.Refresh(0);
				_003CdefaultMotionItem_003E5__2.BindOnSelected(photographSetupView.OnSelectedMotionItem);
				_003CdefaultMotionItem_003E5__2.BindOnCanExecuteChange(photographSetupView.OnCanExecuteChangeFunc);
				_003CdefaultMotionItem_003E5__2.SetUiActive(visibility: false);
				photographSetupView.MotionItemMap.Add(0, _003CdefaultMotionItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdefaultMotionItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdefaultMotionItem_003E5__2 = null;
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
	private struct _003CInitializeCameraSetup_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		private UUIItem _003CoptionSetupSourceItem_003E5__2;

		private UUIItem _003CvalueSetupSourceItem_003E5__3;

		private UUIItem _003CdropDownSetupSourceItem_003E5__4;

		private UUIItem _003CvalueWithoutTitleSetupSourceItem_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Invalid comparison between Unknown and I4
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Invalid comparison between Unknown and I4
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<PhotoSetup> oldPhotoSetupConfigList = PhotographConfig.Instance.GetOldPhotoSetupConfigList();
					_003CoptionSetupSourceItem_003E5__2 = photographSetupView.GetItem(5);
					_003CvalueSetupSourceItem_003E5__3 = photographSetupView.GetItem(6);
					_003CdropDownSetupSourceItem_003E5__4 = photographSetupView.GetItem(13);
					_003CvalueWithoutTitleSetupSourceItem_003E5__5 = photographSetupView.GetItem(14);
					_003CoptionSetupSourceItem_003E5__2.SetUIActive(true);
					_003CvalueSetupSourceItem_003E5__3.SetUIActive(true);
					_003CdropDownSetupSourceItem_003E5__4.SetUIActive(true);
					_003CvalueWithoutTitleSetupSourceItem_003E5__5.SetUIActive(true);
					List<UniTask> list = new List<UniTask>();
					bool flag = (int)Info.Instance.PlatformType == 8;
					bool flag2 = (int)Info.Instance.PlatformType == 9;
					List<PhotoSetup>.Enumerator enumerator = oldPhotoSetupConfigList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhotoSetup current = enumerator.Current;
							if ((current.ValueType != 2 || photographSetupView.RoleAnimType == ERoleMainAnimInstanceType.BaseRole) && (!flag || current.IsShowInPS5) && (!flag2 || current.IsShowInXbox))
							{
								list.Add(photographSetupView.NewCameraSetupItem(current.Id, (EPhotoSetupValueType)current.ValueType, (EPhotoSetupOptionType)current.Type));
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
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeCameraSetup_003Ed__52>(ref val2, ref this);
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
				_003CoptionSetupSourceItem_003E5__2.SetUIActive(false);
				_003CvalueSetupSourceItem_003E5__3.SetUIActive(false);
				_003CdropDownSetupSourceItem_003E5__4.SetUIActive(false);
				_003CvalueWithoutTitleSetupSourceItem_003E5__5.SetUIActive(false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CoptionSetupSourceItem_003E5__2 = null;
				_003CvalueSetupSourceItem_003E5__3 = null;
				_003CdropDownSetupSourceItem_003E5__4 = null;
				_003CvalueWithoutTitleSetupSourceItem_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CoptionSetupSourceItem_003E5__2 = null;
			_003CvalueSetupSourceItem_003E5__3 = null;
			_003CdropDownSetupSourceItem_003E5__4 = null;
			_003CvalueWithoutTitleSetupSourceItem_003E5__5 = null;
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
	private struct _003CInitializeExpressionSetup_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		private UUIItem _003CexpressionSourceItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0124;
				}
				List<PhotoMontage> list = ConfigCommon.ToList<PhotoMontage>(PhotographConfig.Instance.GetPhotoMontageConfigListBySkinIdAndMainAnim(photographSetupView.SkinId, photographSetupView.RoleAnimType));
				if (list != null)
				{
					list.Sort((PhotoMontage aConfig, PhotoMontage bConfig) => aConfig.Sort - bConfig.Sort);
					_003CexpressionSourceItem_003E5__2 = photographSetupView.GetItem(4);
					_003CexpressionSourceItem_003E5__2.SetUIActive(true);
					List<UniTask> list2 = new List<UniTask>();
					List<PhotoMontage>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhotoMontage current = enumerator.Current;
							if (current.MotionType == 1)
							{
								list2.Add(photographSetupView.NewExpressionItem(current.Id));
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeExpressionSetup_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0124;
				}
				goto end_IL_000e;
				IL_0124:
				val.GetResult();
				_003CexpressionSourceItem_003E5__2.SetUIActive(false);
				if (photographSetupView.ExpressionItemSet.Count != 0 && photographSetupView.TabItemMap.TryGetValue(EPhotoSettingMode.ExpressionSetup, out UUIExtendToggle value) && value != null)
				{
					((ULGUIBehaviour)value).RootUIComp.Get().SetUIActive(true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CexpressionSourceItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CexpressionSourceItem_003E5__2 = null;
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
	private struct _003CInitializeFilterSetup_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					photographSetupView.PhotoFilterTab = new PhotographTab();
					list.Add(photographSetupView.PhotoFilterTab.CreateThenShowByActorAsync(((UActorComponent)photographSetupView.GetExtendToggle(9)).GetOwner()));
					UUIItem item = photographSetupView.GetItem(3);
					UUIItem item2 = photographSetupView.GetItem(5);
					AActor actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item);
					PhotoFilterToggleItem photoFilterToggleItem = new PhotoFilterToggleItem();
					list.Add(photoFilterToggleItem.CreateThenShowByActorAsync(actor));
					photoFilterToggleItem.Initialize();
					photoFilterToggleItem.BindSetSubOptionVisible(photographSetupView.SetFilterOptionVisible);
					photoFilterToggleItem.BindDeselectOnFilterItem(photographSetupView.DeselectOnFilterItem);
					photographSetupView.FilterToggleItem = photoFilterToggleItem;
					IEnumerator<PhotoFilter> enumerator = PhotographConfig.Instance.GetAllPhotoFilterConfig().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhotoFilter current = enumerator.Current;
							list.Add(photographSetupView.NewFilterItem(current.Id));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeFilterSetup_003Ed__59>(ref val2, ref this);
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
	private struct _003CInitializeMotionSetup_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		private UUIItem _003CexpressionSourceItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				List<PhotoMontage> list = ConfigCommon.ToList<PhotoMontage>(PhotographConfig.Instance.GetPhotoMontageConfigListBySkinIdAndMainAnim(photographSetupView.SkinId, photographSetupView.RoleAnimType));
				if (list != null)
				{
					list.Sort((PhotoMontage aConfig, PhotoMontage bConfig) => aConfig.Sort - bConfig.Sort);
					_003CexpressionSourceItem_003E5__2 = photographSetupView.GetItem(4);
					_003CexpressionSourceItem_003E5__2.SetUIActive(true);
					List<UniTask> list2 = new List<UniTask> { photographSetupView.CreateDefaultMotionItem() };
					List<PhotoMontage>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhotoMontage current = enumerator.Current;
							if (current.MotionType == 0)
							{
								list2.Add(photographSetupView.NewMotionItem(current.Id));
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeMotionSetup_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_012f;
				}
				goto end_IL_000e;
				IL_012f:
				val.GetResult();
				_003CexpressionSourceItem_003E5__2.SetUIActive(false);
				if (photographSetupView.MotionItemMap.Count != 0 && photographSetupView.TabItemMap.TryGetValue(EPhotoSettingMode.MotionSetup, out UUIExtendToggle value) && value != null)
				{
					((ULGUIBehaviour)value).RootUIComp.Get().SetUIActive(true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CexpressionSourceItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CexpressionSourceItem_003E5__2 = null;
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
	private struct _003CNewCameraSetupItem_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		public EPhotoSetupOptionType optionType;

		public int setupId;

		public EPhotoSetupValueType setupValueType;

		private PhotographOptionSetup _003CsetupItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private PhotographValueSetup _003CtempItem_003E5__3;

		private PhotographDropDownSetup _003CsetupItem_003E5__4;

		private PhotographValueWithoutTitleSetup _003CsetupItem_003E5__5;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				UUIItem item;
				Awaiter val;
				UUIItem item2;
				AActor actor;
				UniTask val2;
				UUIItem item3;
				AActor actor2;
				UUIItem item4;
				AActor actor3;
				UUIItem item5;
				AActor actor4;
				switch (num)
				{
				default:
					item = photographSetupView.GetItem(3);
					switch (optionType)
					{
					case EPhotoSetupOptionType.Option:
						goto IL_004e;
					case EPhotoSetupOptionType.Value:
						goto IL_0125;
					case EPhotoSetupOptionType.DropDown:
						goto IL_01e5;
					case EPhotoSetupOptionType.ValueWithoutTitle:
						goto IL_02a6;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b1;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0272;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_02a6:
					item2 = photographSetupView.GetItem(14);
					actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item);
					_003CsetupItem_003E5__5 = new PhotographValueWithoutTitleSetup();
					val2 = _003CsetupItem_003E5__5.CreateByActorAsync(actor);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewCameraSetupItem_003Ed__53>(ref val, ref this);
						return;
					}
					break;
					IL_01b1:
					val.GetResult();
					_003CtempItem_003E5__3.InitializeById(setupId);
					photographSetupView.SetupItemMap.Add(setupValueType, _003CtempItem_003E5__3);
					goto end_IL_000e;
					IL_01e5:
					item3 = photographSetupView.GetItem(13);
					actor2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)item3).GetOwner(), (USceneComponent?)(object)item);
					_003CsetupItem_003E5__4 = new PhotographDropDownSetup();
					val2 = _003CsetupItem_003E5__4.CreateThenShowByActorAsync(actor2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewCameraSetupItem_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_0272;
					IL_004e:
					item4 = photographSetupView.GetItem(5);
					actor3 = LguiUtil.Instance.DuplicateActor(((UActorComponent)item4).GetOwner(), (USceneComponent?)(object)item);
					_003CsetupItem_003E5__2 = new PhotographOptionSetup();
					val2 = _003CsetupItem_003E5__2.CreateThenShowByActorAsync(actor3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewCameraSetupItem_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_00da;
					IL_0272:
					val.GetResult();
					_003CsetupItem_003E5__4.InitializeById(setupId);
					photographSetupView.SetupItemMap.Add(setupValueType, _003CsetupItem_003E5__4);
					goto end_IL_000e;
					IL_0125:
					item5 = photographSetupView.GetItem(6);
					actor4 = LguiUtil.Instance.DuplicateActor(((UActorComponent)item5).GetOwner(), (USceneComponent?)(object)item);
					_003CtempItem_003E5__3 = new PhotographValueSetup();
					val2 = _003CtempItem_003E5__3.CreateThenShowByActorAsync(actor4);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewCameraSetupItem_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_01b1;
					IL_00da:
					val.GetResult();
					_003CsetupItem_003E5__2.InitializeById(setupId);
					_003CsetupItem_003E5__2.BindOnIndexChanged(photographSetupView.OnSetupIndexChanged);
					photographSetupView.SetupItemMap.Add(setupValueType, _003CsetupItem_003E5__2);
					goto end_IL_000e;
				}
				val.GetResult();
				_003CsetupItem_003E5__5.InitializeById(setupId);
				photographSetupView.SetupItemMap.Add(setupValueType, _003CsetupItem_003E5__5);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewExpressionItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		public int montageId;

		private PhotographExpressionItem _003CexpressionItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = photographSetupView.GetItem(3);
					UUIItem item2 = photographSetupView.GetItem(4);
					AActor actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item);
					_003CexpressionItem_003E5__2 = new PhotographExpressionItem();
					UniTask val = _003CexpressionItem_003E5__2.CreateByActorAsync(actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewExpressionItem_003Ed__36>(ref val2, ref this);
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
				_003CexpressionItem_003E5__2.Refresh(montageId);
				_003CexpressionItem_003E5__2.BindOnSelected(photographSetupView.OnSelectedExpressionItem);
				photographSetupView.ExpressionItemSet.Add(_003CexpressionItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CexpressionItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CexpressionItem_003E5__2 = null;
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
	private struct _003CNewFilterItem_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		public int filterId;

		private PhotoFilterItem _003CfilterItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = photographSetupView.GetItem(3);
					UUIItem item2 = photographSetupView.GetItem(10);
					AActor actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item);
					_003CfilterItem_003E5__2 = new PhotoFilterItem();
					UniTask val = _003CfilterItem_003E5__2.CreateByActorAsync(actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewFilterItem_003Ed__60>(ref val2, ref this);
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
				_003CfilterItem_003E5__2.Refresh(filterId);
				_003CfilterItem_003E5__2.BindOnSelected(photographSetupView.OnSelectedFilterItem);
				_003CfilterItem_003E5__2.BindScrollToSelectedItem(photographSetupView.ScrollToSelectedItem);
				photographSetupView.FilterItemMap.Add(filterId, _003CfilterItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfilterItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfilterItem_003E5__2 = null;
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
	private struct _003CNewMotionItem_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		public int montageId;

		private PhotographExpressionItem _003CmotionItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = photographSetupView.GetItem(3);
					UUIItem item2 = photographSetupView.GetItem(4);
					AActor actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)item2).GetOwner(), (USceneComponent?)(object)item);
					_003CmotionItem_003E5__2 = new PhotographExpressionItem();
					UniTask val = _003CmotionItem_003E5__2.CreateByActorAsync(actor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewMotionItem_003Ed__45>(ref val2, ref this);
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
				_003CmotionItem_003E5__2.Refresh(montageId);
				_003CmotionItem_003E5__2.BindOnSelected(photographSetupView.OnSelectedMotionItem);
				_003CmotionItem_003E5__2.BindOnCanExecuteChange(photographSetupView.OnCanExecuteChangeFunc);
				photographSetupView.MotionItemMap.Add(montageId, _003CmotionItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmotionItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmotionItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotographSetupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotographSetupView photographSetupView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (photographSetupView.OpenParam is PhotographSetupViewParams photographSetupViewParams)
					{
						photographSetupView.PhotoSetupMode = photographSetupViewParams.PhotoSetupMode;
						photographSetupView.SkinId = photographSetupViewParams.SkinId;
						photographSetupView.RoleAnimType = photographSetupViewParams.RoleAnimType;
						photographSetupView.InitTabToggle();
						val2 = photographSetupView.InitializeExpressionSetup();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
							return;
						}
						goto IL_00dc;
					}
					Log.Instance.Error((ELogModule)295, (ELogAuthor)59, "Invalid OpenParam", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a0;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00dc:
					val.GetResult();
					val2 = photographSetupView.InitializeCameraSetup();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_013e;
					IL_01a0:
					val.GetResult();
					val2 = photographSetupView.InitializeFilterSetup();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					break;
					IL_013e:
					val.GetResult();
					val2 = photographSetupView.InitializeMotionSetup();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_01a0;
				}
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

	private int SkinId;

	private EPhotoSettingMode PhotoSetupMode = EPhotoSettingMode.CameraSetup;

	private ERoleMainAnimInstanceType RoleAnimType = ERoleMainAnimInstanceType.CommonAnim;

	private readonly HashSet<PhotographExpressionItem> ExpressionItemSet = new HashSet<PhotographExpressionItem>();

	private readonly Dictionary<int, PhotographExpressionItem> MotionItemMap = new Dictionary<int, PhotographExpressionItem>();

	private readonly Dictionary<int, PhotoFilterItem> FilterItemMap = new Dictionary<int, PhotoFilterItem>();

	private PhotoFilterToggleItem? FilterToggleItem;

	private PhotographTab? PhotoFilterTab;

	private PhotographExpressionItem? SelectedExpressionItem;

	private PhotographExpressionItem? SelectedMotionItem;

	private PhotoFilterItem? SelectedFilterItem;

	public UUIScrollViewWithScrollbarComponent UiScrollView;

	private readonly Dictionary<EPhotoSetupValueType, IPhotographSetupItem> SetupItemMap = new Dictionary<EPhotoSetupValueType, IPhotographSetupItem>();

	private UUIInturnAnimController? AnimationController;

	private Dictionary<EPhotoSettingMode, UUIExtendToggle>? TabItemMap = new Dictionary<EPhotoSettingMode, UUIExtendToggle>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIExtendToggle)),
			(9, typeof(UUIExtendToggle)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIScrollViewWithScrollbarComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnClickedSetup)),
			(1, new Action<EToggleState>(OnClickedExpression)),
			(2, new Action<EToggleState>(OnClickedMotion)),
			(9, new Action<EToggleState>(OnClickedFilter)),
			(7, new Action(OnClickedCloseButton))
		};
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
	}

	private void OnClickedExpression(EToggleState toggleState)
	{
		RefreshTabState(EPhotoSettingMode.ExpressionSetup);
	}

	private void OnClickedSetup(EToggleState toggleState)
	{
		RefreshTabState(EPhotoSettingMode.CameraSetup);
	}

	private void OnClickedMotion(EToggleState toggleState)
	{
		RefreshTabState(EPhotoSettingMode.MotionSetup);
	}

	private void OnClickedFilter(EToggleState toggleState)
	{
		ServerStorageBoolean serverStorageBoolean = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)21) as ServerStorageBoolean;
		if (serverStorageBoolean.Get() ?? true)
		{
			serverStorageBoolean.Set(false);
			EventSystem.Instance.Emit(EEventName.RedDotFilter);
			PhotoFilterTab?.RefreshRedDot();
		}
		RefreshTabState(EPhotoSettingMode.FilterSetup);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetItem(3)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		AnimationController = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		SelectTabToggle(PhotoSetupMode, selectOn: true, bFireEvent: true);
		SelectDefaultMotion();
		UiScrollView = GetScrollViewWithScrollbar(12);
		GetItem(16).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		ClearMotionItem();
		ClearExpressionItem();
		ClearSetupItem();
		ClearFilterItem();
		TabItemMap.Clear();
		TabItemMap = null;
		PhotoFilterTab.Destroy();
		FilterToggleItem.Destroy();
	}

	private void ScrollToSelectedItem(PhotoFilterItem item)
	{
		TTimerAction val2 = default;
		((ULGUIBehaviour)UiScrollView).OnLateUpdate.Bind((Action<float>)((float deltaTime) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)UiScrollView).ContentUIItem.Get()).RelativeLocation;
					FVector2D val4 = new FVector2D(ref relativeLocation);
					((UUIScrollViewComponent)UiScrollView).StopMovement();
					UiScrollView.ScrollToBottom(ref val4, item.GetRootItem(), false);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			UUIScrollViewWithScrollbarComponent uiScrollView = UiScrollView;
			if (uiScrollView != null && ((UnrealObject)uiScrollView).IsValid())
			{
				((FScriptDelegate)((ULGUIBehaviour)UiScrollView).OnLateUpdate).Unbind();
			}
		}));
	}

	private void ScrollToSelectedItem(PhotographExpressionItem item)
	{
		TTimerAction val2 = default;
		((ULGUIBehaviour)UiScrollView).OnLateUpdate.Bind((Action<float>)((float deltaTime) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float _) =>
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)UiScrollView).ContentUIItem.Get()).RelativeLocation;
					FVector2D val4 = new FVector2D(ref relativeLocation);
					((UUIScrollViewComponent)UiScrollView).StopMovement();
					UiScrollView.ScrollToBottom(ref val4, item.GetRootItem(), false);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			UUIScrollViewWithScrollbarComponent uiScrollView = UiScrollView;
			if (uiScrollView != null && ((UnrealObject)uiScrollView).IsValid())
			{
				((FScriptDelegate)((ULGUIBehaviour)UiScrollView).OnLateUpdate).Unbind();
			}
		}));
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Emit(EEventName.OnPhotographSetUpViewVisibleChanged, p1: true);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.OnPhotographSetUpViewVisibleChanged, p1: false);
	}

	public void SetPanelVisible(bool isShow)
	{
		GetItem(11).SetUIActive(isShow);
		GetItem(16).SetUIActive(!isShow);
	}

	private void InitTabToggle()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		UUIExtendToggle extendToggle2 = GetExtendToggle(1);
		UUIExtendToggle extendToggle3 = GetExtendToggle(2);
		UUIExtendToggle extendToggle4 = GetExtendToggle(9);
		if (extendToggle2 != null)
		{
			((ULGUIBehaviour)extendToggle2).RootUIComp.Get().SetUIActive(false);
		}
		if (extendToggle3 != null)
		{
			((ULGUIBehaviour)extendToggle3).RootUIComp.Get().SetUIActive(false);
		}
		GetItem(10).SetUIActive(false);
		TabItemMap.Add(EPhotoSettingMode.CameraSetup, extendToggle);
		TabItemMap.Add(EPhotoSettingMode.ExpressionSetup, extendToggle2);
		TabItemMap.Add(EPhotoSettingMode.MotionSetup, extendToggle3);
		TabItemMap.Add(EPhotoSettingMode.FilterSetup, extendToggle4);
	}

	private void RefreshTabState(EPhotoSettingMode newMode)
	{
		foreach (KeyValuePair<EPhotoSettingMode, UUIExtendToggle> item in TabItemMap)
		{
			EPhotoSettingMode key = item.Key;
			UUIExtendToggle value = item.Value;
			if (key != newMode)
			{
				value.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		SetPhotoSetupMode(newMode);
	}

	private void SelectTabToggle(EPhotoSettingMode newMode, bool selectOn, bool bFireEvent = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(selectOn ? 1 : 0);
		if (TabItemMap.TryGetValue(newMode, out UUIExtendToggle value))
		{
			value.SetToggleStateForce(val, bFireEvent, false, false);
		}
	}

	private void SetPhotoSetupMode(EPhotoSettingMode newMode)
	{
		PhotoSetupMode = newMode;
		SetCameraSetupVisible(newMode == EPhotoSettingMode.CameraSetup);
		SetExpressionVisible(newMode == EPhotoSettingMode.ExpressionSetup);
		SetMotionVisible(newMode == EPhotoSettingMode.MotionSetup);
		SetFilterVisible(newMode == EPhotoSettingMode.FilterSetup);
	}

	[AsyncStateMachine(typeof(_003CInitializeExpressionSetup_003Ed__35))]
	private UniTask InitializeExpressionSetup()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeExpressionSetup_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeExpressionSetup_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewExpressionItem_003Ed__36))]
	private UniTask NewExpressionItem(int montageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewExpressionItem_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.montageId = montageId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewExpressionItem_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearExpressionItem()
	{
		foreach (PhotographExpressionItem item in ExpressionItemSet)
		{
			item.Destroy();
		}
		ExpressionItemSet.Clear();
		SelectedExpressionItem = null;
	}

	private void SetExpressionVisible(bool bVisible)
	{
		foreach (PhotographExpressionItem item in ExpressionItemSet)
		{
			item.SetActive(bVisible);
		}
		UUIInturnAnimController? animationController = AnimationController;
		if (animationController != null)
		{
			animationController.Play("Start03", -1, false);
		}
	}

	private void OnSelectedExpressionItem(PhotographExpressionItem expressionItem, bool bSelectOn)
	{
		if (bSelectOn)
		{
			SelectOnExpressionItem(expressionItem);
		}
		else
		{
			DeselectOnExpressionItem(expressionItem);
		}
	}

	private void SelectOnExpressionItem(PhotographExpressionItem expressionItem)
	{
		if (SelectedExpressionItem != null)
		{
			SelectedExpressionItem.SetSelected(bSelected: false);
		}
		int photoMontageId = expressionItem.GetPhotoMontageId();
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		PhotographController.Instance.PlayPhotoMontage(getCurrentEntity, photoMontageId);
		SelectedExpressionItem = expressionItem;
		SelectedExpressionItem.SetSelected(bSelected: true);
		ScrollToSelectedItem(SelectedExpressionItem);
	}

	private void DeselectOnExpressionItem(PhotographExpressionItem expressionItem)
	{
		if (SelectedExpressionItem == expressionItem)
		{
			PhotographController.Instance.ResetPhotoMontage();
			SelectedExpressionItem = null;
		}
	}

	private void SelectDefaultMotion()
	{
		int montageId = PhotographModel.Instance.MontageId;
		if (MotionItemMap.TryGetValue(montageId, out PhotographExpressionItem value) && SelectedMotionItem != value)
		{
			if (SelectedMotionItem != null)
			{
				SelectedMotionItem.SetSelected(bSelected: false);
			}
			SelectedMotionItem = value;
			SelectedMotionItem?.SetSelected(bSelected: true);
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeMotionSetup_003Ed__43))]
	private UniTask InitializeMotionSetup()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeMotionSetup_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeMotionSetup_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDefaultMotionItem_003Ed__44))]
	private UniTask CreateDefaultMotionItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDefaultMotionItem_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDefaultMotionItem_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewMotionItem_003Ed__45))]
	private UniTask NewMotionItem(int montageId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewMotionItem_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.montageId = montageId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewMotionItem_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetMotionVisible(bool bVisible)
	{
		foreach (PhotographExpressionItem value in MotionItemMap.Values)
		{
			value.SetActive(bVisible);
		}
	}

	private void ClearMotionItem()
	{
		foreach (PhotographExpressionItem value in MotionItemMap.Values)
		{
			value.Destroy();
		}
		MotionItemMap.Clear();
		SelectedMotionItem = null;
	}

	private bool OnCanExecuteChangeFunc(PhotographExpressionItem motionItem)
	{
		return SelectedMotionItem != motionItem;
	}

	private void OnSelectedMotionItem(PhotographExpressionItem motionItem, bool bSelectOn)
	{
		if (bSelectOn)
		{
			SelectOnMotionItem(motionItem);
		}
		else
		{
			DeselectOnMotionItem(motionItem);
		}
	}

	private void SelectOnMotionItem(PhotographExpressionItem motionItem)
	{
		if (SelectedMotionItem != null)
		{
			SelectedMotionItem.SetSelected(bSelected: false);
		}
		int photoMontageId = motionItem.GetPhotoMontageId();
		if (photoMontageId == 0)
		{
			PhotographController.Instance.ResetPhotoMontage();
		}
		else
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			PhotographController.Instance.PlayPhotoMontage(getCurrentEntity, photoMontageId);
		}
		SelectedMotionItem = motionItem;
		SelectedMotionItem.SetSelected(bSelected: true);
		ScrollToSelectedItem(SelectedMotionItem);
	}

	private void DeselectOnMotionItem(PhotographExpressionItem motionItem)
	{
		if (SelectedMotionItem == motionItem)
		{
			PhotographController.Instance.ResetPhotoMontage();
			SelectedMotionItem = null;
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeCameraSetup_003Ed__52))]
	private UniTask InitializeCameraSetup()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeCameraSetup_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeCameraSetup_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewCameraSetupItem_003Ed__53))]
	private UniTask NewCameraSetupItem(int setupId, EPhotoSetupValueType setupValueType, EPhotoSetupOptionType optionType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CNewCameraSetupItem_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.setupId = setupId;
		obj.setupValueType = setupValueType;
		obj.optionType = optionType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewCameraSetupItem_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSetupIndexChanged(int index)
	{
		RefreshAllOptionEnable();
		SelectDefaultMotion();
	}

	private IPhotographSetupItem? GetSetupItem(EPhotoSetupValueType valueType)
	{
		if (SetupItemMap.TryGetValue(valueType, out IPhotographSetupItem value))
		{
			return value;
		}
		return null;
	}

	private void ClearSetupItem()
	{
		foreach (IPhotographSetupItem value in SetupItemMap.Values)
		{
			value.Destroy();
		}
		SetupItemMap.Clear();
	}

	private void SetCameraSetupVisible(bool bVisible)
	{
		foreach (IPhotographSetupItem value in SetupItemMap.Values)
		{
			value.SetActive(bVisible);
		}
		if (bVisible)
		{
			RefreshAllOptionEnable();
		}
	}

	private void RefreshAllOptionEnable()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		foreach (IPhotographSetupItem value4 in SetupItemMap.Values)
		{
			value4.SetEnable(bEnable: true);
		}
		IReadOnlyDictionary<EPhotoSetupValueType, float> allPhotographOption = PhotographModel.Instance.GetAllPhotographOption();
		PhotographConfig instance = PhotographConfig.Instance;
		foreach (KeyValuePair<EPhotoSetupValueType, float> item in allPhotographOption)
		{
			EPhotoSetupValueType key = item.Key;
			float value = item.Value;
			Nullable photoSetupConfig = instance.GetPhotoSetupConfig(key);
			if (!photoSetupConfig.HasValue)
			{
				continue;
			}
			PhotoSetup value2 = photoSetupConfig.Value;
			if (value2.Type != 0)
			{
				continue;
			}
			value2 = photoSetupConfig.Value;
			Nullable subOptions = value2.GetSubOptions((int)value);
			if (subOptions.HasValue)
			{
				IntArray value3 = subOptions.Value;
				int arrayIntLength = value3.ArrayIntLength;
				for (int i = 0; i < arrayIntLength; i++)
				{
					value3 = subOptions.Value;
					EPhotoSetupValueType valueType = (EPhotoSetupValueType)value3.ArrayInt(i);
					GetSetupItem(valueType)?.SetEnable(bEnable: false);
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeFilterSetup_003Ed__59))]
	private UniTask InitializeFilterSetup()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeFilterSetup_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeFilterSetup_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewFilterItem_003Ed__60))]
	private UniTask NewFilterItem(int filterId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFilterItem_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.filterId = filterId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFilterItem_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearFilterItem()
	{
		foreach (PhotoFilterItem value in FilterItemMap.Values)
		{
			value.Destroy();
		}
		FilterItemMap.Clear();
		SelectedFilterItem = null;
	}

	private void SetFilterVisible(bool bVisible)
	{
		FilterToggleItem.SetActive(bVisible);
		if (!bVisible)
		{
			SetFilterOptionVisible(bVisible: false);
			return;
		}
		UUIInturnAnimController? animationController = AnimationController;
		if (animationController != null)
		{
			animationController.Play("Start02", -1, false);
		}
	}

	private void SetFilterOptionVisible(bool bVisible, bool isClickToggle = false)
	{
		foreach (PhotoFilterItem value2 in FilterItemMap.Values)
		{
			if (bVisible)
			{
				value2.ShowFilterItem();
				int photographFilter = PhotographModel.Instance.GetPhotographFilter();
				if (value2.GetPhotoFilterId() == photographFilter)
				{
					SelectedFilterItem = value2;
				}
			}
			else
			{
				value2.PlayDisappearSequence(isClickToggle);
			}
		}
		if (bVisible & isClickToggle)
		{
			UUIInturnAnimController? animationController = AnimationController;
			if (animationController != null)
			{
				animationController.Play("SwitchIn", -1, false);
			}
		}
		if (bVisible && SelectedFilterItem == null && FilterItemMap.TryGetValue(1, out PhotoFilterItem value))
		{
			PhotographModel.Instance.SetPhotographFilter(value.GetPhotoFilterId());
			SelectedFilterItem = value;
			SelectedFilterItem.SetSelected(bSelected: true);
		}
	}

	private void OnSelectedFilterItem(PhotoFilterItem filterItem, bool bSelectOn)
	{
		if (bSelectOn)
		{
			SelectOnFilterItem(filterItem);
		}
	}

	private void SelectOnFilterItem(PhotoFilterItem filterItem)
	{
		if (SelectedFilterItem != null)
		{
			SelectedFilterItem.SetSelected(bSelected: false);
		}
		SelectedFilterItem = filterItem;
		SelectedFilterItem.SetSelected(bSelected: true);
		ScrollToSelectedItem(SelectedFilterItem);
	}

	private void DeselectOnFilterItem()
	{
		if (SelectedFilterItem != null)
		{
			SelectedFilterItem.SetSelected(bSelected: false);
			SelectedFilterItem = null;
			PhotographModel.Instance.ClearSelectedPhotographFilter();
		}
	}
}
