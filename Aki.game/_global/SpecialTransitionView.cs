using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SpecialTransitionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		PanelFull,
		SpineNode,
		TexBg,
		LoadingItem,
		NextButton,
		TxtInfo,
		DynamicNode1,
		DynamicNode2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitContent_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialTransitionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionView specialTransitionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ISpecialTransitionViewParams? param = specialTransitionView.Param;
					if (param == null || !param.SpineId.HasValue)
					{
						goto IL_00a0;
					}
					UniTask val = specialTransitionView.LoadSpine(specialTransitionView.Param.SpineId.Value, isLoop: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitContent_003Ed__8>(ref val2, ref this);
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
				goto IL_00a0;
				IL_0119:
				if (specialTransitionView.Param?.AkEvent != null)
				{
					specialTransitionView.PlayAkEvent(specialTransitionView.Param.AkEvent);
				}
				goto end_IL_000e;
				IL_00a0:
				if (specialTransitionView.Param?.BgPath != null)
				{
					specialTransitionView.LoadTextureBg(specialTransitionView.Param.BgPath);
				}
				ISpecialTransitionViewParams? param2 = specialTransitionView.Param;
				if (param2 != null)
				{
					ICustomShowUi? customShowUi = param2.CustomShowUi;
					if (customShowUi != null && customShowUi.IsHideCircle.HasValue && specialTransitionView.Param.CustomShowUi.IsHideCircle != true)
					{
						goto IL_0119;
					}
				}
				specialTransitionView.GetItem(3).SetUIActive(false);
				goto IL_0119;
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
	private struct _003CLoadSpine_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public SpecialTransitionView _003C_003E4__this;

		public bool isLoop;

		private string _003CanimationName_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionView specialTransitionView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_012d;
				}
				Nullable config = ConfigSpineBackgroundById.GetConfig(id, true);
				string text = default;
				UUIItem item = default;
				if (config.HasValue)
				{
					text = null;
					_003CanimationName_003E5__2 = null;
					SpineBackground value;
					if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
					{
						value = config.Value;
						string text2;
						if (!StringUtils.IsEmpty(value.UiPrefabIdMaleVariant))
						{
							value = config.Value;
							text2 = value.UiPrefabIdMaleVariant;
						}
						else
						{
							value = config.Value;
							text2 = value.UiPrefabId;
						}
						text = text2;
						value = config.Value;
						string text3;
						if (!StringUtils.IsEmpty(value.AnimationNameMaleVariant))
						{
							value = config.Value;
							text3 = value.AnimationNameMaleVariant;
						}
						else
						{
							value = config.Value;
							text3 = value.AnimationName;
						}
						_003CanimationName_003E5__2 = text3;
					}
					else
					{
						value = config.Value;
						text = value.UiPrefabId;
						value = config.Value;
						_003CanimationName_003E5__2 = value.AnimationName;
					}
					item = specialTransitionView.GetItem(1);
					specialTransitionView.ChildSpineView = new ChildSpineView();
					goto IL_012d;
				}
				Log.Instance.Error((ELogModule)124, (ELogAuthor)88, "SpecialTransitionView LoadSpine 配置不存在", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				goto end_IL_000e;
				IL_012d:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = specialTransitionView.ChildSpineView.CreateThenShowByResourceIdAsync(text, item);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSpine_003Ed__10>(ref val2, ref this);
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
				catch (Exception ex)
				{
					if (ex != null)
					{
						Exception ex2 = ex;
						Log.Instance.ErrorWithStack((ELogModule)124, (ELogAuthor)88, "SpecialTransitionView LoadSpine 异常", ex2, new ReadOnlySpan<(string, object)>(("error", (object)ex2.Message)));
					}
					else
					{
						Log.Instance.Error((ELogModule)124, (ELogAuthor)88, "SpecialTransitionView LoadSpine 异常", new ReadOnlySpan<(string, object)>(("error", (object)ex)));
					}
				}
				specialTransitionView.ChildSpineView.PlaySpineAnimation(_003CanimationName_003E5__2, isLoop);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CanimationName_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CanimationName_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialTransitionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialTransitionView specialTransitionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialTransitionView.Param = specialTransitionView.OpenParam as ISpecialTransitionViewParams;
					int hierarchyIndex = BlackScreenFadeController.Instance.GetHierarchyIndex();
					UUIItem? rootItem = specialTransitionView.RootItem;
					if (rootItem != null)
					{
						rootItem.SetHierarchyIndex(hierarchyIndex);
					}
					UniTask val = specialTransitionView.InitContent();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private ISpecialTransitionViewParams? Param;

	private ChildSpineView? ChildSpineView;

	private int AudioHandle = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		if (AudioHandle != -1)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)null);
			AudioHandle = -1;
		}
	}

	[AsyncStateMachine(typeof(_003CInitContent_003Ed__8))]
	private UniTask InitContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitContent_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitContent_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayAkEvent(string akEvent)
	{
		if (!StringUtils.IsEmpty(akEvent))
		{
			string text = AudioSystem.Instance.parseAudioEventPath(akEvent);
			if (text != null)
			{
				AudioHandle = AudioSystem.Instance.PostEvent(text);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSpine_003Ed__10))]
	public UniTask LoadSpine(int id, bool isLoop)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpine_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.isLoop = isLoop;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpine_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LoadTextureBg(string path)
	{
		TrySetTextureByPath(path, GetTexture(2));
	}
}
