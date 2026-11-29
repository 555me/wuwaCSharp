using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BlackCoastActivityTaskView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int PanelBg = 1;

		public const int DotLayout = 2;

		public const int Dot = 3;

		public const int TaskLayout = 4;

		public const int TaskItem = 5;

		public const int ButtonPre = 6;

		public const int ButtonNext = 7;

		public const int TextProgress = 8;

		public const int CG = 9;

		public const int TextName = 10;

		public const int TextureIcon = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitView_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlackCoastActivityTaskView _003C_003E4__this;

		public int index;

		private Nullable _003CstageConfig_003E5__2;

		private UUITexture _003Ctexture_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackCoastActivityTaskView blackCoastActivityTaskView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					blackCoastActivityTaskView.CurrentSelectedIndex = index;
					blackCoastActivityTaskView.PageDotLayout.GetLayoutItemByIndex(blackCoastActivityTaskView.CurrentSelectedIndex).UpdateShow(show: true);
					int stageId = blackCoastActivityTaskView.StageIdList[blackCoastActivityTaskView.CurrentSelectedIndex];
					BlackCoastStageInfo stageById = blackCoastActivityTaskView.ActivityBaseData.GetStageById(stageId);
					_003CstageConfig_003E5__2 = ActivityBlackCoastConfig.Instance.GetStageConfig(stageById.StageId);
					_003Ctexture_003E5__3 = blackCoastActivityTaskView.GetTexture(11);
					((ULGUIBehaviour)blackCoastActivityTaskView.GetButton(6)).RootUIComp.Get().SetUIActive(blackCoastActivityTaskView.CurrentSelectedIndex > 0);
					((ULGUIBehaviour)blackCoastActivityTaskView.GetButton(7)).RootUIComp.Get().SetUIActive(blackCoastActivityTaskView.CurrentSelectedIndex < blackCoastActivityTaskView.StageIdList.Count - 1);
					blackCoastActivityTaskView.ActivityBaseData.SaveNewStageFlag(stageId);
					blackCoastActivityTaskView.RefreshTaskList(stageById.GetTaskList(), playGridAnim: true);
					UniTask val = blackCoastActivityTaskView.MediaPlayer.LoadVideoAndPlay(stageById.StageId.ToString(), stageById.GetVideoSource(), isLooping: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitView_003Ed__23>(ref val2, ref this);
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
				BlackCoastThemeStageRe value = _003CstageConfig_003E5__2.Value;
				blackCoastActivityTaskView.SetTextureShowUntilLoaded(value.TextureSmall, _003Ctexture_003E5__3);
				blackCoastActivityTaskView.RefreshStageInfo();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstageConfig_003E5__2 = null;
				_003Ctexture_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstageConfig_003E5__2 = null;
			_003Ctexture_003E5__3 = null;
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
	private struct _003CLoadMaterial_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlackCoastActivityTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackCoastActivityTaskView blackCoastActivityTaskView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					BlackCoastActivityTaskView blackCoastActivityTaskView2 = _003C_003E4__this;
					CustomPromise loadPromise = new CustomPromise();
					blackCoastActivityTaskView.CancelLoad();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("M_VideoTexture");
					blackCoastActivityTaskView.HandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						((UUIBatchGeometryRenderable)blackCoastActivityTaskView2.GetTexture(9)).SetCustomUIMaterial(material);
						loadPromise.SetResult();
					}), 102, blackCoastActivityTaskView.MemoryTag);
					UniTask promise = loadPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMaterial_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlackCoastActivityTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Invalid comparison between Unknown and I4
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackCoastActivityTaskView blackCoastActivityTaskView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					blackCoastActivityTaskView.CaptionItem = new PopupCaptionItem(blackCoastActivityTaskView.GetItem(0));
					blackCoastActivityTaskView.CaptionItem.SetCloseCallBack(blackCoastActivityTaskView.CloseView);
					blackCoastActivityTaskView.PageDotLayout = new GenericLayout<PageDot<int>, int>((UUILayoutBase)(object)blackCoastActivityTaskView.GetHorizontalLayout(2), blackCoastActivityTaskView.InitPageDot);
					blackCoastActivityTaskView.TaskScroll = new GenericLayout<BlackCoastTaskItem, BlackCoastTaskData>((UUILayoutBase)(object)blackCoastActivityTaskView.GetVerticalLayout(4), blackCoastActivityTaskView.CreateTaskItem);
					if ((int)Info.Instance.PlatformType == 2)
					{
						val2 = blackCoastActivityTaskView.LoadMaterial();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00f3;
					}
					goto IL_00fa;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020b;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fa:
					blackCoastActivityTaskView.MediaPlayer = new MediaPlayer(blackCoastActivityTaskView.GetTexture(9));
					if (blackCoastActivityTaskView.OpenParam is object[] array && array.Length >= 2)
					{
						ActivityBlackCoastData activityBlackCoastData = array[0] as ActivityBlackCoastData;
						int item = Convert.ToInt32(array[1]);
						if (activityBlackCoastData != null)
						{
							blackCoastActivityTaskView.ActivityBaseData = activityBlackCoastData;
							blackCoastActivityTaskView.CaptionItem.SetTitle(blackCoastActivityTaskView.ActivityBaseData.GetTitle());
							blackCoastActivityTaskView.StageIdList = new List<int>(blackCoastActivityTaskView.ActivityBaseData.GetAllStagesId());
							blackCoastActivityTaskView.CurrentSelectedIndex = (blackCoastActivityTaskView.StageIdList.Contains(item) ? blackCoastActivityTaskView.StageIdList.IndexOf(item) : 0);
							val2 = blackCoastActivityTaskView.PageDotLayout.RefreshByDataAsync(blackCoastActivityTaskView.StageIdList);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_020b;
						}
					}
					goto end_IL_000e;
					IL_020b:
					val.GetResult();
					val2 = blackCoastActivityTaskView.InitView(blackCoastActivityTaskView.CurrentSelectedIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_00f3:
					val.GetResult();
					goto IL_00fa;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshView_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlackCoastActivityTaskView _003C_003E4__this;

		public int index;

		private Nullable _003CstageConfig_003E5__2;

		private UUITexture _003Ctexture_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackCoastActivityTaskView blackCoastActivityTaskView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_020c;
					}
					blackCoastActivityTaskView.PageDotLayout.GetLayoutItemByIndex(blackCoastActivityTaskView.CurrentSelectedIndex).UpdateShow(show: false);
					blackCoastActivityTaskView.CurrentSelectedIndex = index;
					blackCoastActivityTaskView.PageDotLayout.GetLayoutItemByIndex(blackCoastActivityTaskView.CurrentSelectedIndex).UpdateShow(show: true);
					int stageId = blackCoastActivityTaskView.StageIdList[blackCoastActivityTaskView.CurrentSelectedIndex];
					BlackCoastStageInfo stageById = blackCoastActivityTaskView.ActivityBaseData.GetStageById(stageId);
					_003CstageConfig_003E5__2 = ActivityBlackCoastConfig.Instance.GetStageConfig(stageById.StageId);
					_003Ctexture_003E5__3 = blackCoastActivityTaskView.GetTexture(11);
					((ULGUIBehaviour)blackCoastActivityTaskView.GetButton(6)).RootUIComp.Get().SetUIActive(blackCoastActivityTaskView.CurrentSelectedIndex > 0);
					((ULGUIBehaviour)blackCoastActivityTaskView.GetButton(7)).RootUIComp.Get().SetUIActive(blackCoastActivityTaskView.CurrentSelectedIndex < blackCoastActivityTaskView.StageIdList.Count - 1);
					blackCoastActivityTaskView.ActivityBaseData.SaveNewStageFlag(stageId);
					blackCoastActivityTaskView.RefreshTaskList(stageById.GetTaskList(), playGridAnim: true);
					blackCoastActivityTaskView.RefreshBg();
					val2 = blackCoastActivityTaskView.PlaySequenceAsync("SwitchOut", blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshView_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				BlackCoastThemeStageRe value = _003CstageConfig_003E5__2.Value;
				blackCoastActivityTaskView.SetTextureShowUntilLoaded(value.TextureSmall, _003Ctexture_003E5__3);
				blackCoastActivityTaskView.RefreshStageInfo();
				val2 = blackCoastActivityTaskView.PlaySequenceAsync("SwitchIn", blockClick: true);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshView_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_020c;
				IL_020c:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstageConfig_003E5__2 = null;
				_003Ctexture_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstageConfig_003E5__2 = null;
			_003Ctexture_003E5__3 = null;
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

	protected ActivityBlackCoastData ActivityBaseData;

	private PopupCaptionItem CaptionItem;

	private GenericLayout<PageDot<int>, int> PageDotLayout;

	private GenericLayout<BlackCoastTaskItem, BlackCoastTaskData> TaskScroll;

	private List<int> StageIdList = new List<int>();

	private int CurrentSelectedIndex;

	private MediaPlayer MediaPlayer;

	private int HandleId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickPre));
		num++;
		span2[num] = (7, new Action(OnClickNext));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMaterial_003Ed__12))]
	private UniTask LoadMaterial()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMaterial_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMaterial_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		ActivityController.Instance.CheckIsActivityClose(null, ActivityBaseData.Id);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshTaskLayout);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshTaskLayout));
	}

	protected override void OnBeforeDestroy()
	{
		MediaPlayer?.Clear();
		MediaPlayer = null;
		CancelLoad();
	}

	private void CancelLoad()
	{
		if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleId = -1;
		}
	}

	private PageDot<int> InitPageDot()
	{
		return new PageDot<int>();
	}

	private BlackCoastTaskItem CreateTaskItem()
	{
		return new BlackCoastTaskItem();
	}

	private void OnRefreshTaskLayout(int activityId)
	{
		if (ActivityBaseData != null && ActivityBaseData.Id == activityId)
		{
			BlackCoastStageInfo stageById = ActivityBaseData.GetStageById(StageIdList[CurrentSelectedIndex]);
			RefreshStageInfo();
			RefreshTaskList(stageById.GetTaskList());
		}
	}

	private void OnClickPre()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		RefreshView(CurrentSelectedIndex - 1);
	}

	private void OnClickNext()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int index = CurrentSelectedIndex + 1;
		BlackCoastStageInfo stageById = ActivityBaseData.GetStageById(StageIdList[index]);
		if (stageById.IsUnlock)
		{
			RefreshView(index);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(stageById.GetLockConditionText());
		}
	}

	[AsyncStateMachine(typeof(_003CInitView_003Ed__23))]
	private UniTask InitView(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitView_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitView_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshView_003Ed__24))]
	private UniTask RefreshView(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshView_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshView_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshStageInfo()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		BlackCoastStageInfo stageById = ActivityBaseData.GetStageById(StageIdList[CurrentSelectedIndex]);
		Nullable stageConfig = ActivityBlackCoastConfig.Instance.GetStageConfig(stageById.StageId);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "BlackCoastTheme_TaskCompleteProgress", new _003C_003Ez__ReadOnlySingleElementList<object>(stageById.GetTaskProgress()));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(10);
		BlackCoastThemeStageRe value = stageConfig.Value;
		instance.SetLocalTextNew(text, value.TitleDetail);
	}

	private void RefreshTaskList(List<BlackCoastTaskData> data, bool playGridAnim = false)
	{
		TaskScroll.RefreshByData(data, null, playGridAnim);
	}

	private void RefreshBg()
	{
		BlackCoastStageInfo stageById = ActivityBaseData.GetStageById(StageIdList[CurrentSelectedIndex]);
		MediaPlayer.PlayVideo(stageById.StageId.ToString(), stageById.GetVideoSource(), isLooping: true);
	}

	private void CloseView()
	{
		CloseMe();
	}
}
