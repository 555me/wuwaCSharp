using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographMapEntrancePanel : WorldMapExtraUiPanel
{
	private sealed class MapAimItem : UiPanelBase
	{
		private enum EComponent
		{
			Ruler01,
			Ruler02,
			SprDesc01Point
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBindAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UUIItem aimRoot;

			public MapAimItem _003C_003E4__this;

			private bool _003CwasActive_003E5__2;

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
				MapAimItem mapAimItem = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						_003CwasActive_003E5__2 = aimRoot.IsUIActiveSelf();
						UniTask val = mapAimItem.CreateThenShowByActorAsync(((UActorComponent)aimRoot).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindAsync_003Ed__3>(ref val2, ref this);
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
					if (!mapAimItem.IsDestroyOrDestroying && ((UnrealObject)aimRoot).IsValid())
					{
						aimRoot.SetUIActive(_003CwasActive_003E5__2);
					}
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

		public UUIBatchGeometryRenderable? Ruler01
		{
			get
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				UUIItem? item = GetItem(0);
				object obj;
				if (item == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)item).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIBatchGeometryRenderable.StaticClass())) : null);
				}
				return (UUIBatchGeometryRenderable?)((obj is UUIBatchGeometryRenderable) ? obj : null);
			}
		}

		public UUIBatchGeometryRenderable? Ruler02
		{
			get
			{
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				UUIItem? item = GetItem(1);
				object obj;
				if (item == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)item).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIBatchGeometryRenderable.StaticClass())) : null);
				}
				return (UUIBatchGeometryRenderable?)((obj is UUIBatchGeometryRenderable) ? obj : null);
			}
		}

		public UUIItem? RecordingRedDot => GetItem(2);

		public MapAimItem()
		{
			SkipDestroyActor = true;
		}

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}

		[AsyncStateMachine(typeof(_003CBindAsync_003Ed__3))]
		public UniTask BindAsync(UUIItem aimRoot)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003CBindAsync_003Ed__3 obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.aimRoot = aimRoot;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003CBindAsync_003Ed__3>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private sealed class TargetPreviewItem : UiPanelBase
	{
		private enum EComponent
		{
			Root,
			TexPic,
			AimAreaTemplate,
			SetRot,
			AreaList
		}

		public UUITexture? Texture => GetTexture(1);

		public UUIItem? AimAreaTemplate => GetItem(2);

		public UUIItem? SetRot => GetItem(3);

		public UUIItem? AreaList => GetItem(4);

		protected override void OnRegisterComponent()
		{
			int num = 5;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUITexture));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIItem));
			ComponentRegisterInfos = list;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseWithSequenceAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				if (!geographMapEntrancePanel.IsClosing)
				{
					geographMapEntrancePanel.IsClosing = true;
					if (geographMapEntrancePanel.MapSequencePlayer != null && GeographUiNodeUtil.HasSequence(geographMapEntrancePanel.GetRootItem(), "Close"))
					{
						CustomPromise<bool> stopPromise = new CustomPromise<bool>();
						UniTask val2 = geographMapEntrancePanel.MapSequencePlayer.PlaySequenceAsync("Close", stopPromise);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseWithSequenceAsync_003Ed__78>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00b8:
				val.GetResult();
				goto IL_00bf;
				IL_00bf:
				geographMapEntrancePanel.ClearLevelContent();
				geographMapEntrancePanel.CloseMe();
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
	private struct _003CCreateTargetPreviewAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				UUIButtonComponent? button = geographMapEntrancePanel.GetButton(11);
				object obj;
				if (button == null)
				{
					obj = null;
				}
				else
				{
					UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
					obj = ((val2 != null) ? ((UActorComponent)val2).GetOwner() : null);
				}
				AActor val3 = (AActor)obj;
				if (val3 != null)
				{
					geographMapEntrancePanel.TargetPreview = new TargetPreviewItem();
					UniTask val4 = geographMapEntrancePanel.TargetPreview.CreateThenShowByActorAsync(val3);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTargetPreviewAsync_003Ed__63>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_00b3:
				val.GetResult();
				geographMapEntrancePanel.ThumbnailTexture = geographMapEntrancePanel.TargetPreview.Texture;
				geographMapEntrancePanel.CompassArrow = geographMapEntrancePanel.TargetPreview.SetRot;
				UUIItem? aimAreaTemplate = geographMapEntrancePanel.TargetPreview.AimAreaTemplate;
				if (aimAreaTemplate != null)
				{
					aimAreaTemplate.SetUIActive(false);
				}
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
	private struct _003CCreateTipsPanelAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				UUIItem item = geographMapEntrancePanel.GetItem(23);
				if (item != null)
				{
					geographMapEntrancePanel.TipsPanel = new GeographMapTipsPanel();
					UniTask val2 = geographMapEntrancePanel.TipsPanel.CreateThenShowByResourceIdAsync("UiItem_PhotoActivityPopupR", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTipsPanelAsync_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				geographMapEntrancePanel.TipsPanel.BaseCloseCallBack = geographMapEntrancePanel.OnCloseTipsPanel;
				geographMapEntrancePanel.TipsPanel.Close(null, playSequence: false);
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
	private struct _003CEnsureGuessPointPoolSizeAsync_003Ed__148 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		public int size;

		private UUIItem _003Croot_003E5__2;

		private GeographGuessPointItem _003Cpoint_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				_003Croot_003E5__2 = geographMapEntrancePanel.GetItem(16);
				if (_003Croot_003E5__2 != null)
				{
					goto IL_00e1;
				}
				goto end_IL_000e;
				IL_00a2:
				val.GetResult();
				_003Cpoint_003E5__3.SetRootSubLayerOrder(geographMapEntrancePanel.GetPanelSubLayerOrder() + -100);
				_003Cpoint_003E5__3.SetUiActive(visibility: false);
				geographMapEntrancePanel.GuessPointPool.Add(_003Cpoint_003E5__3);
				_003Cpoint_003E5__3 = null;
				goto IL_00e1;
				IL_00e1:
				if (geographMapEntrancePanel.GuessPointPool.Count < size)
				{
					_003Cpoint_003E5__3 = new GeographGuessPointItem();
					UniTask val2 = _003Cpoint_003E5__3.CreateThenShowByResourceIdAsync("UiItem_PhotoActivityMapPoint", _003Croot_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureGuessPointPoolSizeAsync_003Ed__148>(ref val, ref this);
						return;
					}
					goto IL_00a2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Croot_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Croot_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				switch (num)
				{
				default:
					geographMapEntrancePanel.ApplyFullFog();
					val2 = geographMapEntrancePanel.CreateTipsPanelAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_007e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00dd:
					val.GetResult();
					item = geographMapEntrancePanel.GetItem(17);
					if (item != null)
					{
						geographMapEntrancePanel.MapAim = new MapAimItem();
						val2 = geographMapEntrancePanel.MapAim.BindAsync(item);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__62>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_007e:
					val.GetResult();
					val2 = geographMapEntrancePanel.CreateTargetPreviewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_00dd;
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
	private struct _003CPlayAnswerRevealAsync_003Ed__154 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					geographMapEntrancePanel.CloseTips(null, playSequence: false);
					geographMapEntrancePanel.ExtraUiPanelComponent.RefreshExtraMark();
					geographMapEntrancePanel.ExtraUiPanelComponent.UpdateMarkItems();
					geographMapEntrancePanel.FocusAnswerPosition(useTween: true);
					goto IL_0093;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_008c;
				IL_008c:
				val.GetResult();
				goto IL_0093;
				IL_0093:
				if (geographMapEntrancePanel.IsMapMoving && !geographMapEntrancePanel.IsPanelDestroyed)
				{
					YieldAwaitable val2 = UniTask.Yield();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAnswerRevealAsync_003Ed__154>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				if (!geographMapEntrancePanel.IsPanelDestroyed)
				{
					geographMapEntrancePanel.ShowTips();
				}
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
	private struct _003CRefreshAfterLevelSwitchAsync_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Cversion_003E5__2 = geographMapEntrancePanel.LevelVersion;
					geographMapEntrancePanel.RefreshTargetPhoto();
					geographMapEntrancePanel.RefreshInfoTexts();
					geographMapEntrancePanel.ExtraUiPanelComponent.RefreshDragAndScaleParam();
					geographMapEntrancePanel.ExpandMapInputArea();
					geographMapEntrancePanel.ExtraUiPanelComponent.RefreshExtraMark();
					geographMapEntrancePanel.RefreshCrosshairAndSubmitState();
					geographMapEntrancePanel.RefreshHintList();
					val2 = geographMapEntrancePanel.RefreshGuessPointsAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAfterLevelSwitchAsync_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0130;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0130:
					val.GetResult();
					if (_003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && !geographMapEntrancePanel.IsPanelDestroyed)
					{
						val2 = geographMapEntrancePanel.RefreshZoneRangeAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAfterLevelSwitchAsync_003Ed__114>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00b7:
					val.GetResult();
					if (_003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && !geographMapEntrancePanel.IsPanelDestroyed)
					{
						val2 = geographMapEntrancePanel.RefreshHintMarkersAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAfterLevelSwitchAsync_003Ed__114>(ref val, ref this);
							return;
						}
						goto IL_0130;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				if (_003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && !geographMapEntrancePanel.IsPanelDestroyed)
				{
					geographMapEntrancePanel.ExtraUiPanelComponent.RefreshDragAndScaleParam();
					geographMapEntrancePanel.ExtraUiPanelComponent.RefreshExtraMark();
					geographMapEntrancePanel.ApplyFullFog();
					geographMapEntrancePanel.FocusInitialPosition();
					geographMapEntrancePanel.ExtraUiPanelComponent.UpdateMarkItems();
				}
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
	private struct _003CRefreshAnswerPointAsync_003Ed__146 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private GeographGuessPointItem _003Citem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00de;
				}
				if (!geographMapEntrancePanel.AnswerMapPosition.HasValue)
				{
					geographMapEntrancePanel.AnswerPointItem?.SetUiActive(visibility: false);
				}
				else
				{
					if (geographMapEntrancePanel.AnswerPointItem != null)
					{
						goto IL_015a;
					}
					UUIItem item = geographMapEntrancePanel.GetItem(16);
					if (item != null && !geographMapEntrancePanel.IsCreatingAnswerPoint)
					{
						_003Cversion_003E5__2 = geographMapEntrancePanel.LevelVersion;
						geographMapEntrancePanel.IsCreatingAnswerPoint = true;
						_003Citem_003E5__3 = new GeographGuessPointItem();
						UniTask val2 = _003Citem_003E5__3.CreateThenShowByResourceIdAsync("UiItem_PhotoActivityMapPoint", item);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAnswerPointAsync_003Ed__146>(ref val, ref this);
							return;
						}
						goto IL_00de;
					}
				}
				goto end_IL_000e;
				IL_00de:
				val.GetResult();
				geographMapEntrancePanel.IsCreatingAnswerPoint = false;
				if (_003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && !geographMapEntrancePanel.IsPanelDestroyed)
				{
					_003Citem_003E5__3.ShowAs(EGeographPointMarkType.True);
					_003Citem_003E5__3.SetAnswerLine(null);
					_003Citem_003E5__3.SetRootSubLayerOrder(geographMapEntrancePanel.GetPanelSubLayerOrder() + -1);
					geographMapEntrancePanel.AnswerPointItem = _003Citem_003E5__3;
					_003Citem_003E5__3 = null;
					goto IL_015a;
				}
				_003Citem_003E5__3.Destroy();
				goto end_IL_000e;
				IL_015a:
				geographMapEntrancePanel.AnswerPointItem.SetUiActive(geographMapEntrancePanel.AnswerMapPosition.HasValue);
				geographMapEntrancePanel.AnswerPointItem.SetCheckVisible(geographMapEntrancePanel.AnswerMapPosition.HasValue && ActivityGeographModel.Instance.IsPhotoCompleted(geographMapEntrancePanel.CurrentLevelId));
				geographMapEntrancePanel.AnswerPointItem.BringToFront();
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
	private struct _003CRefreshGuessPointsAsync_003Ed__145 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private int _003ClevelId_003E5__3;

		private List<GeographPoint> _003Cguesses_003E5__4;

		private int _003Ccount_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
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
						goto IL_02a5;
					}
					_003Cversion_003E5__2 = geographMapEntrancePanel.LevelVersion;
					_003ClevelId_003E5__3 = geographMapEntrancePanel.CurrentLevelId;
					_003Cguesses_003E5__4 = ActivityGeographModel.Instance.GetLevel(_003ClevelId_003E5__3)?.RecentGuesses;
					_003Ccount_003E5__5 = _003Cguesses_003E5__4?.Count ?? 0;
					val2 = geographMapEntrancePanel.EnsureGuessPointPoolSizeAsync(_003Ccount_003E5__5);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGuessPointsAsync_003Ed__145>(ref val, ref this);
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
				if (_003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && !geographMapEntrancePanel.IsPanelDestroyed)
				{
					geographMapEntrancePanel.GuessPointMapPositions.Clear();
					geographMapEntrancePanel.GuessPointShowAnswerLine.Clear();
					GeographAnswer answer = ActivityGeographModel.Instance.GetAnswer(_003ClevelId_003E5__3);
					geographMapEntrancePanel.AnswerMapPosition = ((answer != null && ActivityGeographModel.Instance.IsGuessCompleted(_003ClevelId_003E5__3)) ? new Nullable(GeographUiUtil.WorldToMapUi(answer.X, answer.Y)) : ((Nullable)null));
					for (int i = 0; i < geographMapEntrancePanel.GuessPointPool.Count; i++)
					{
						GeographGuessPointItem geographGuessPointItem = geographMapEntrancePanel.GuessPointPool[i];
						if (i >= _003Ccount_003E5__5)
						{
							geographGuessPointItem.SetUiActive(visibility: false);
							geographGuessPointItem.SetAnswerLine(null);
							continue;
						}
						GeographPoint val3 = _003Cguesses_003E5__4[i];
						geographMapEntrancePanel.GuessPointMapPositions.Add(GeographUiUtil.WorldToMapUi(val3.X, val3.Y));
						geographMapEntrancePanel.GuessPointShowAnswerLine.Add(geographMapEntrancePanel.AnswerMapPosition.HasValue && val3.Score >= 100);
						geographGuessPointItem.SetUiActive(visibility: true);
						bool flag = i == _003Ccount_003E5__5 - 1;
						geographGuessPointItem.ShowAs(flag ? EGeographPointMarkType.New : EGeographPointMarkType.History);
						geographGuessPointItem.SetScore(val3.Score);
						geographGuessPointItem.SetAlpha(GetGuessPointAlpha(i, _003Ccount_003E5__5));
					}
					val2 = geographMapEntrancePanel.RefreshAnswerPointAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGuessPointsAsync_003Ed__145>(ref val, ref this);
						return;
					}
					goto IL_02a5;
				}
				goto end_IL_000e;
				IL_02a5:
				val.GetResult();
				geographMapEntrancePanel.RefreshGuessPointScreenPositions();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cguesses_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cguesses_003E5__4 = null;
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
	private struct _003CRefreshHintMarkersAsync_003Ed__172 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private int _003ClevelId_003E5__3;

		private UUIItem _003Croot_003E5__4;

		private GeographLevel _003Clevel_003E5__5;

		private List<GeographHint>.Enumerator _003C_003E7__wrap5;

		private GeographHint _003Chint_003E5__7;

		private GeographHintMarkerItem _003Cmarker_003E5__8;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0079;
				}
				_003Cversion_003E5__2 = geographMapEntrancePanel.LevelVersion;
				_003ClevelId_003E5__3 = geographMapEntrancePanel.CurrentLevelId;
				_003Croot_003E5__4 = geographMapEntrancePanel.GetItem(16);
				_003Clevel_003E5__5 = ActivityGeographModel.Instance.GetLevel(_003ClevelId_003E5__3);
				if (_003Croot_003E5__4 != null && _003Clevel_003E5__5 != null)
				{
					_003C_003E7__wrap5 = _003Clevel_003E5__5.UsedHints.GetEnumerator();
					goto IL_0079;
				}
				goto end_IL_000e;
				IL_0079:
				try
				{
					if (num != 0)
					{
						goto IL_0207;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0143;
					IL_0143:
					val.GetResult();
					geographMapEntrancePanel.LoadingHintStages.Remove(_003Chint_003E5__7.Stage);
					if (_003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && !geographMapEntrancePanel.IsPanelDestroyed)
					{
						_003Cmarker_003E5__8.SetHint(_003ClevelId_003E5__3, GeographUiUtil.WorldToMapUi(_003Chint_003E5__7.X, _003Chint_003E5__7.Y));
						_003Cmarker_003E5__8.SetHintVisible(ActivityGeographModel.Instance.IsHintOpened(_003ClevelId_003E5__3, _003Chint_003E5__7.Stage), immediate: true);
						geographMapEntrancePanel.HintMarkers[_003Chint_003E5__7.Stage] = _003Cmarker_003E5__8;
						_003Cmarker_003E5__8 = null;
						_003Chint_003E5__7 = null;
						goto IL_0207;
					}
					_003Cmarker_003E5__8.Destroy();
					goto end_IL_000e;
					IL_0207:
					while (_003C_003E7__wrap5.MoveNext())
					{
						_003Chint_003E5__7 = _003C_003E7__wrap5.Current;
						if (geographMapEntrancePanel.HintMarkers.ContainsKey(_003Chint_003E5__7.Stage) || !geographMapEntrancePanel.LoadingHintStages.Add(_003Chint_003E5__7.Stage))
						{
							continue;
						}
						_003Cmarker_003E5__8 = new GeographHintMarkerItem();
						UniTask val2 = _003Cmarker_003E5__8.InitAsync(_003Croot_003E5__4, _003Chint_003E5__7.Stage);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshHintMarkersAsync_003Ed__172>(ref val, ref this);
							return;
						}
						goto IL_0143;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap5/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap5 = default;
				if (_003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && !geographMapEntrancePanel.IsPanelDestroyed)
				{
					List<GeographHint>.Enumerator enumerator = _003Clevel_003E5__5.UsedHints.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							GeographHint current = enumerator.Current;
							if (geographMapEntrancePanel.HintMarkers.TryGetValue(current.Stage, out GeographHintMarkerItem value))
							{
								value.SetHint(_003ClevelId_003E5__3, GeographUiUtil.WorldToMapUi(current.X, current.Y));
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
					geographMapEntrancePanel.RefreshHintRangeIndicators();
					geographMapEntrancePanel.UpdateHintFocus();
					geographMapEntrancePanel.RefreshHintMarkerScreenPositions();
					geographMapEntrancePanel.RefreshCrosshairAndSubmitState();
					geographMapEntrancePanel.TryConsumePendingOpenHint();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Croot_003E5__4 = null;
				_003Clevel_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Croot_003E5__4 = null;
			_003Clevel_003E5__5 = null;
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
	private struct _003CRefreshHintRangeIndicatorsNextFrameAsync_003Ed__166 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private int _003Cversion_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cversion_003E5__2 = geographMapEntrancePanel.LevelVersion;
					UniTask val = UniTaskEx.NextFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshHintRangeIndicatorsNextFrameAsync_003Ed__166>(ref val2, ref this);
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
				if (!geographMapEntrancePanel.IsPanelDestroyed && _003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion)
				{
					geographMapEntrancePanel.RefreshHintRangeIndicators();
				}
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
	private struct _003CRefreshZoneRangeAsync_003Ed__106 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private (GeographVector2DInt Center, int Radius)? _003Ccircle_003E5__2;

		private GeographZoneRangeItem _003CzoneRange_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				}
				if (geographMapEntrancePanel.IsPanelDestroyed || geographMapEntrancePanel.IsLevelContentCleared || !geographMapEntrancePanel.IsGeographPanelShowing || geographMapEntrancePanel.CurrentLevelId == 0)
				{
					geographMapEntrancePanel.ZoneRangeItem?.SetVisible(visible: false);
				}
				else if (geographMapEntrancePanel.IsAnswerRevealed)
				{
					geographMapEntrancePanel.ZoneRangeItem?.SetVisible(visible: false);
				}
				else
				{
					int reachedHintCircleCount = geographMapEntrancePanel.GetReachedHintCircleCount();
					int hintCircleConfirmedIndex = ActivityGeographModel.Instance.GetHintCircleConfirmedIndex(geographMapEntrancePanel.CurrentLevelId);
					if (!geographMapEntrancePanel.HasCapturedZoneRangeBaseline && ActivityGeographModel.Instance.GetLevel(geographMapEntrancePanel.CurrentLevelId) != null)
					{
						geographMapEntrancePanel.HasCapturedZoneRangeBaseline = true;
						geographMapEntrancePanel.ZoneRangePromptedCount = reachedHintCircleCount;
					}
					int num2 = hintCircleConfirmedIndex + 1;
					if (reachedHintCircleCount > geographMapEntrancePanel.ZoneRangePromptedCount && reachedHintCircleCount > num2 && ActivityGeographConfig.Instance.GetHintCircle(geographMapEntrancePanel.CurrentLevelId, num2).HasValue)
					{
						geographMapEntrancePanel.ShowZoneRangePrompt(num2, reachedHintCircleCount);
					}
					if (hintCircleConfirmedIndex < 0)
					{
						geographMapEntrancePanel.ZoneRangeItem?.SetVisible(visible: false);
					}
					else
					{
						_003Ccircle_003E5__2 = ActivityGeographConfig.Instance.GetHintCircle(geographMapEntrancePanel.CurrentLevelId, hintCircleConfirmedIndex);
						if (!_003Ccircle_003E5__2.HasValue)
						{
							geographMapEntrancePanel.ZoneRangeItem?.SetVisible(visible: false);
						}
						else
						{
							BaseMap? baseMap = geographMapEntrancePanel.ExtraUiPanelComponent.WorldMapUiComponent?.Map;
							UUIItem val2 = baseMap?.GetRootItem();
							UUIItem val3 = baseMap?.MarkContainer;
							if (val2 != null && val3 != null)
							{
								_003CzoneRange_003E5__3 = geographMapEntrancePanel.ZoneRangeItem ?? (geographMapEntrancePanel.ZoneRangeItem = new GeographZoneRangeItem());
								val = _003CzoneRange_003E5__3.EnsureCreatedAsync(val2, val3).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshZoneRangeAsync_003Ed__106>(ref val, ref this);
									return;
								}
								goto IL_01fe;
							}
						}
					}
				}
				goto end_IL_000e;
				IL_01fe:
				if (val.GetResult() && !geographMapEntrancePanel.IsPanelDestroyed && !geographMapEntrancePanel.IsLevelContentCleared && geographMapEntrancePanel.IsGeographPanelShowing)
				{
					FVector2D centerMapUi = GeographUiUtil.WorldToMapUi(_003Ccircle_003E5__2.Value.Center.X, _003Ccircle_003E5__2.Value.Center.Y);
					float radiusMapUi = GeographUiUtil.WorldLengthToMapUi(_003Ccircle_003E5__2.Value.Radius);
					_003CzoneRange_003E5__3.SetCircle(centerMapUi, radiusMapUi);
					_003CzoneRange_003E5__3.SetVisible(visible: true);
					if (geographMapEntrancePanel.ShouldFocusZoneRange)
					{
						geographMapEntrancePanel.ShouldFocusZoneRange = false;
						geographMapEntrancePanel.FocusZoneRange(_003Ccircle_003E5__2.Value.Center);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CzoneRange_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CzoneRange_003E5__3 = null;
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
	private struct _003CShowTipsNextFrameAsync_003Ed__164 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapEntrancePanel _003C_003E4__this;

		private int _003Cversion_003E5__2;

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
			GeographMapEntrancePanel geographMapEntrancePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cversion_003E5__2 = geographMapEntrancePanel.LevelVersion;
					geographMapEntrancePanel.ShowTips();
					UniTask val = UniTaskEx.NextFrame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTipsNextFrameAsync_003Ed__164>(ref val2, ref this);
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
				if (!geographMapEntrancePanel.IsPanelDestroyed && _003Cversion_003E5__2 == geographMapEntrancePanel.LevelVersion && geographMapEntrancePanel.IsAnswerRevealed)
				{
					geographMapEntrancePanel.ShowTips();
				}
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

	private PopupCaptionToggleItem? ShowMarkToggleItem;

	private PopupCaptionItem? PreviewCaption;

	private ButtonItem? SubmitButtonItem;

	private LongPressButton? ZoomInButton;

	private LongPressButton? ZoomOutButton;

	private int CurrentLevelId;

	private readonly List<GeographGuessPointItem> GuessPointPool = new List<GeographGuessPointItem>();

	private readonly List<FVector2D> GuessPointMapPositions = new List<FVector2D>();

	private readonly List<bool> GuessPointShowAnswerLine = new List<bool>();

	private Nullable AnswerMapPosition;

	private GeographGuessPointItem? AnswerPointItem;

	private bool IsCreatingAnswerPoint;

	private FVector2D CrosshairScreenAnchor;

	private Nullable OriginalMapRootSize;

	private Nullable ExpandedMapRootSize;

	private readonly Dictionary<int, GeographHintMarkerItem> HintMarkers = new Dictionary<int, GeographHintMarkerItem>();

	private readonly List<GeographHintMarkerItem> OpenedHintMarkers = new List<GeographHintMarkerItem>();

	private GeographZoneRangeItem? ZoneRangeItem;

	private bool IsGeographPanelShowing;

	private const EConfirmBoxConfigId HintCircleConfirmBoxId = EConfirmBoxConfigId.WeaponLevelUpThreeCondition;

	private const string HintCircleConfirmTextKey = "Geograph_HintCircleConfirm";

	private int ZoneRangePromptedCount = -1;

	private bool HasCapturedZoneRangeBaseline;

	private bool IsZoneRangePromptOpening;

	private bool ShouldFocusZoneRange;

	private readonly HashSet<int> LoadingHintStages = new HashSet<int>();

	private int FocusedHintStage;

	private int PendingOpenHintStage;

	private int FocusingHintStage;

	private UUITexture? ThumbnailTexture;

	private readonly Dictionary<int, (UUIItem? Thumbnail, UUIItem? Preview)> HintRangeIndicators = new Dictionary<int, (UUIItem, UUIItem)>();

	private bool IsLevelContentCleared;

	private UUIItem? CompassArrow;

	private TargetPreviewItem? TargetPreview;

	private MapAimItem? MapAim;

	private bool IsShowingMapMarks;

	private bool WasAnswerRevealed;

	private GeographMapTipsPanel? TipsPanel;

	private bool IsPanelDestroyed;

	private UDataTable? DtAreaToMaskCode;

	private HashSet<int>? AllFogIds;

	private int LevelVersion;

	private LevelSequencePlayer? MapSequencePlayer;

	private LevelSequencePlayer? AimSequencePlayer;

	private UUIBatchGeometryRenderable? HorizonScaleXTexture;

	private UUIBatchGeometryRenderable? HorizonScaleYTexture;

	private LevelSequencePlayer? RecordingRedDotPlayer;

	private bool IsAimChecked;

	private bool IsPreviewPopupClosing;

	private bool IsClosing;

	private readonly FName NameSliderX = FNameUtil.GetDynamicFName("SliderX").Value;

	public new ActivityGeographDefine.GeographMapEntrancePanelParam? OpenParam => base.OpenParam as ActivityGeographDefine.GeographMapEntrancePanelParam;

	private bool IsAnswerRevealed => ActivityGeographModel.Instance.IsGuessCompleted(CurrentLevelId);

	private bool IsTipsOpening
	{
		get
		{
			if (TipsPanel != null)
			{
				return !TipsPanel.IsUiCloseComplete;
			}
			return false;
		}
	}

	private bool IsPreviewPopupOpen
	{
		get
		{
			UUIItem? item = GetItem(19);
			if (item != null && item.IsUIActiveSelf())
			{
				return !IsPreviewPopupClosing;
			}
			return false;
		}
	}

	private WorldMapMoveComponent? MoveComponent => ExtraUiPanelComponent.WorldMapUiComponent?.MoveComponent;

	private bool IsMapMoving => MoveComponent?.IsTweeningMove ?? false;

	public GeographMapEntrancePanel(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent extraUiPanelComponent)
		: base(panelName, extraUiPanelComponent)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISliderComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (14, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (11, new Action(OnClickEnlargeTargetPhoto));
		num++;
		span2[num] = (13, (Action<EToggleState>)((EToggleState _) =>
		{
			OnClickHint(1);
		}));
		num++;
		span2[num] = (14, (Action<EToggleState>)((EToggleState _) =>
		{
			OnClickHint(2);
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__62))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTargetPreviewAsync_003Ed__63))]
	private UniTask CreateTargetPreviewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTargetPreviewAsync_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTargetPreviewAsync_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTipsPanelAsync_003Ed__64))]
	private UniTask CreateTipsPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTipsPanelAsync_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTipsPanelAsync_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseTipsPanel()
	{
		ExtraUiPanelComponent.ClearClickItem();
	}

	private void ShowTips()
	{
		EnsureAnswerMarkCreated();
		TipsPanel?.ShowPanel(CurrentLevelId, ExtraUiPanelComponent.WorldMapUiComponent?.Map, GetAnswerMarkItem());
	}

	private void EnsureAnswerMarkCreated()
	{
		if (IsAnswerRevealed)
		{
			GeographAnswer answer = ActivityGeographModel.Instance.GetAnswer(CurrentLevelId);
			if (answer != null && answer.MapMarkId != 0)
			{
				MapModel.Instance.CreateTempMapMark(answer.MapMarkId);
			}
		}
	}

	private MarkItem? GetAnswerMarkItem()
	{
		GeographAnswer answer = ActivityGeographModel.Instance.GetAnswer(CurrentLevelId);
		if (answer == null || answer.MapMarkId == 0)
		{
			return null;
		}
		return ExtraUiPanelComponent.WorldMapUiComponent?.Map?.GetMarkItem(EMarkType.GeographAnswer, answer.MapMarkId);
	}

	private void CloseTips(Action? onClosed = null, bool playSequence = true)
	{
		if (!IsTipsOpening)
		{
			onClosed?.Invoke();
		}
		else
		{
			TipsPanel?.Close(onClosed, playSequence);
		}
	}

	protected override void OnStart()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			ActivityGeographController.Instance.ExitGameplayMapToMainView(CurrentLevelId);
		});
		ShowMarkToggleItem = new PopupCaptionToggleItem();
		ShowMarkToggleItem.CreateThenShowByActor(((UActorComponent)GetItem(1)).GetOwner());
		ShowMarkToggleItem.SetClickToggleCallback(OnToggleShowMark);
		PreviewCaption = new PopupCaptionItem(GetItem(20));
		PreviewCaption.SetCloseCallBack(OnClickClosePreviewPopup);
		UUIButtonComponent? button = GetButton(15);
		SubmitButtonItem = new ButtonItem((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		SubmitButtonItem.SetFunction((int _) =>
		{
			OnClickSubmit();
		});
		InitZoomButton();
		UUIExtendToggle? extendToggle = GetExtendToggle(13);
		if (extendToggle != null)
		{
			extendToggle.OnUndeterminedClicked.Add((Action)(() =>
			{
				OnClickHint(1);
			}));
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(14);
		if (extendToggle2 != null)
		{
			extendToggle2.OnUndeterminedClicked.Add((Action)(() =>
			{
				OnClickHint(2);
			}));
		}
		TargetPreviewItem? targetPreview = TargetPreview;
		if (targetPreview != null)
		{
			UUIItem? aimAreaTemplate = targetPreview.AimAreaTemplate;
			if (aimAreaTemplate != null)
			{
				aimAreaTemplate.SetUIActive(false);
			}
		}
		UUIItem item = GetItem(17);
		CrosshairScreenAnchor = (FVector2D)((item != null) ? item.GetAnchorOffset() : new FVector2D(0f, 0f));
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(19);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(22);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		InitMapSequenceNodes();
		ActivityGeographModel.Instance.IsGeographMapOpen = true;
		EventSystem.Instance.Add<int>(EEventName.GeographLevelUpdate, OnLevelUpdate);
		EventSystem.Instance.Add(EEventName.WorldMapPositionChanged, (Action)OnMapPositionChanged);
		EventSystem.Instance.Add(EEventName.WorldMapAfterChangeMap, (Action)FocusInitialPosition);
		EventSystem.Instance.Add(EEventName.WorldMapAfterChangeMap, (Action)ApplyFullFog);
		EventSystem.Instance.Add(EEventName.WorldMapAfterChangeMap, (Action)RefreshZoneRangeOnMapChanged);
		EventSystem.Instance.Add(EEventName.OnWorldMapExtraUiOpen, (Delegate)new Action<EWorldMapExtraUiPanelName>(OnWorldMapExtraUiOpened));
		EventSystem.Instance.Add(EEventName.OnWorldMapExtraUiClose, (Delegate)new Action<EWorldMapExtraUiPanelName>(OnWorldMapExtraUiClosed));
		EventSystem.Instance.Add<IReadOnlyDictionary<int, bool>>(EEventName.MapOpenFogFullUpdate, OnMapFogFullUpdate);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnUiViewportSizeChanged);
	}

	protected override void OnBeforeShow()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		IsGeographPanelShowing = true;
		WasAnswerRevealed = IsAnswerRevealed;
		RemoveStaleAnswerTempMarks(CurrentLevelId);
		RefreshTargetPhoto();
		RefreshInfoTexts();
		UniTaskExtensions.Forget(RefreshGuessPointsAsync());
		RefreshCrosshairAndSubmitState();
		RefreshHintList();
		UniTaskExtensions.Forget(RefreshHintMarkersAsync());
		UniTaskExtensions.Forget(RefreshZoneRangeAsync());
		FocusInitialPosition();
		RefreshHorizonScale();
	}

	protected override void OnAfterShow()
	{
		ExpandMapInputArea();
		PlayMapStartSequence();
	}

	protected override void OnBeforeHide()
	{
		IsGeographPanelShowing = false;
		ZoneRangeItem?.SetVisible(visible: false);
	}

	protected override void OnBeforeDestroy()
	{
		IsPanelDestroyed = true;
		DestroyHintRangeIndicators();
		ZoneRangeItem?.Destroy();
		ZoneRangeItem = null;
		ResetZoneRangePromptState();
		RestoreMapInputArea();
		EventSystem.Instance.Remove<int>(EEventName.GeographLevelUpdate, OnLevelUpdate);
		EventSystem.Instance.Remove(EEventName.WorldMapPositionChanged, (Action)OnMapPositionChanged);
		EventSystem.Instance.Remove(EEventName.WorldMapAfterChangeMap, (Action)FocusInitialPosition);
		EventSystem.Instance.Remove(EEventName.WorldMapAfterChangeMap, (Action)ApplyFullFog);
		EventSystem.Instance.Remove(EEventName.WorldMapAfterChangeMap, (Action)RefreshZoneRangeOnMapChanged);
		EventSystem.Instance.Remove(EEventName.OnWorldMapExtraUiOpen, (Delegate)new Action<EWorldMapExtraUiPanelName>(OnWorldMapExtraUiOpened));
		EventSystem.Instance.Remove(EEventName.OnWorldMapExtraUiClose, (Delegate)new Action<EWorldMapExtraUiPanelName>(OnWorldMapExtraUiClosed));
		EventSystem.Instance.Remove<IReadOnlyDictionary<int, bool>>(EEventName.MapOpenFogFullUpdate, OnMapFogFullUpdate);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnUiViewportSizeChanged);
		ZoomInButton?.OnDestroy();
		ZoomOutButton?.OnDestroy();
		ReleaseMapSequenceNodes();
		MapAim?.Destroy();
		MapAim = null;
		IsShowingMapMarks = false;
		ActivityGeographModel.Instance.IsShowingMapMarks = false;
		ActivityGeographModel.Instance.IsGeographMapOpen = false;
	}

	private void InitMapSequenceNodes()
	{
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			MapSequencePlayer = new LevelSequencePlayer(rootItem);
			MapSequencePlayer.BindSequenceCloseEvent(OnMapSequenceEnd);
			UUIBatchGeometryRenderable val = MapAim?.Ruler01;
			UUIBatchGeometryRenderable val2 = MapAim?.Ruler02;
			if (HasMaterial(val, "MI_HorizonScaleY"))
			{
				HorizonScaleXTexture = val2;
				HorizonScaleYTexture = val;
			}
			else
			{
				HorizonScaleXTexture = val;
				HorizonScaleYTexture = val2;
			}
			UUIItem item = GetItem(17);
			if (item != null && GeographUiNodeUtil.HasSequence(item, "Checked"))
			{
				AimSequencePlayer = new LevelSequencePlayer(item);
			}
			UUIItem val3 = MapAim?.RecordingRedDot;
			if (val3 != null && GeographUiNodeUtil.HasSequence(val3, "AutoLoop"))
			{
				RecordingRedDotPlayer = new LevelSequencePlayer(val3);
			}
			if (HorizonScaleXTexture == null || HorizonScaleYTexture == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("HasX", HorizonScaleXTexture != null);
				buffer[1] = ("HasY", HorizonScaleYTexture != null);
				instance.Warn((ELogModule)202, (ELogAuthor)124, "[GeographMapEntrancePanel] 未找到地图刻度材质节点", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (AimSequencePlayer == null)
			{
				Log.Instance.Warn((ELogModule)202, (ELogAuthor)124, "[GeographMapEntrancePanel] 未找到瞄准框动效节点", new ReadOnlySpan<(string, object)>(("Index", (object)17)));
			}
			if (RecordingRedDotPlayer == null)
			{
				Log.Instance.Warn((ELogModule)202, (ELogAuthor)124, "[GeographMapEntrancePanel] 未找到小红点闪动节点", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private static bool HasMaterial(UUIBatchGeometryRenderable? renderable, string materialKeyword)
	{
		object obj;
		if (renderable == null)
		{
			obj = null;
		}
		else
		{
			UMaterialInterface customUIMaterial = renderable.GetCustomUIMaterial();
			obj = ((customUIMaterial != null) ? ((UnrealUObject)customUIMaterial).GetName() : null);
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			return text.Contains(materialKeyword);
		}
		return false;
	}

	private void ReleaseMapSequenceNodes()
	{
		MapSequencePlayer?.Clear();
		MapSequencePlayer = null;
		AimSequencePlayer?.Clear();
		AimSequencePlayer = null;
		RecordingRedDotPlayer?.Clear();
		RecordingRedDotPlayer = null;
		HorizonScaleXTexture = null;
		HorizonScaleYTexture = null;
	}

	[AsyncStateMachine(typeof(_003CCloseWithSequenceAsync_003Ed__78))]
	public UniTask CloseWithSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseWithSequenceAsync_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseWithSequenceAsync_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayMapStartSequence()
	{
		PlayMapSequence("Start");
		RecordingRedDotPlayer?.PlaySequencePurely("AutoLoop");
	}

	private void PlayMapSequence(string sequenceName)
	{
		if (MapSequencePlayer != null && GeographUiNodeUtil.HasSequence(GetRootItem(), sequenceName))
		{
			MapSequencePlayer.PlaySequencePurely(sequenceName);
		}
	}

	private void OnMapSequenceEnd(string sequenceName)
	{
		if (!(sequenceName != "PopupOut") && IsPreviewPopupClosing)
		{
			IsPreviewPopupClosing = false;
			UUIItem? item = GetItem(19);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void RefreshHorizonScale()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		Nullable crosshairAimedMapPosition = GetCrosshairAimedMapPosition();
		(GeographVector2DInt, GeographVector2DInt)? crosshairMoveBox = ActivityGeographConfig.Instance.GetCrosshairMoveBox(CurrentLevelId);
		if (crosshairAimedMapPosition.HasValue && crosshairMoveBox.HasValue)
		{
			(int, int) tuple = GeographUiUtil.MapUiToWorld(crosshairAimedMapPosition.Value.X, crosshairAimedMapPosition.Value.Y);
			GeographVector2DInt item = crosshairMoveBox.Value.Item1;
			GeographVector2DInt item2 = crosshairMoveBox.Value.Item2;
			int num = item2.X - item.X;
			int num2 = item2.Y - item.Y;
			float num3 = 10f;
			if (HorizonScaleXTexture != null && num != 0 && num3 > 0f)
			{
				float num4 = Fraction((double)(tuple.Item1 - item.X) * (double)num3 / (double)num);
				HorizonScaleXTexture.SetCustomMaterialScalarParameter(NameSliderX, num4);
			}
			if (HorizonScaleYTexture != null && num2 != 0 && num3 > 0f)
			{
				float num5 = Fraction((double)(tuple.Item2 - item.Y) * (double)num3 / (double)num2);
				HorizonScaleYTexture.SetCustomMaterialScalarParameter(NameSliderX, num5);
			}
		}
	}

	private static float Fraction(double value)
	{
		return (float)(value - Math.Floor(value));
	}

	private void UpdateAimState()
	{
		SetAimChecked(FocusedHintStage != 0 || IsCrosshairOnAnswerMark());
	}

	private void SetAimChecked(bool isChecked)
	{
		if (isChecked != IsAimChecked)
		{
			IsAimChecked = isChecked;
			string sequenceName = (isChecked ? "Checked" : "Unchecked");
			AimSequencePlayer?.PlaySequencePurely(sequenceName);
		}
	}

	public override EMarkType[] GetExtraMarkTypes()
	{
		if (!IsShowingMapMarks)
		{
			return ActivityGeographDefine.AnswerOnlyMarkTypes;
		}
		return Array.Empty<EMarkType>();
	}

	public override int[]? GetExtraMarkIds()
	{
		GeographAnswer answer = ActivityGeographModel.Instance.GetAnswer(CurrentLevelId);
		if (!IsShowingMapMarks || !IsAnswerRevealed || answer == null || answer.MapMarkId == 0)
		{
			return null;
		}
		return new int[1] { answer.MapMarkId };
	}

	public override float GetDefaultMapScale()
	{
		return 100f;
	}

	public override float GetMaxMapScale()
	{
		return ActivityGeographConfig.Instance.GetMapZoomRange(CurrentLevelId).Max * 100f;
	}

	public override float GetMinMapScale()
	{
		return ActivityGeographConfig.Instance.GetMapZoomRange(CurrentLevelId).Min * 100f;
	}

	public override UUISliderComponent? GetScaleSlider()
	{
		return GetSlider(5);
	}

	public override Vector2D ClampMapPosition(Vector2D position, float mapScale)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		(GeographVector2DInt, GeographVector2DInt)? crosshairMoveBox = ActivityGeographConfig.Instance.GetCrosshairMoveBox(CurrentLevelId);
		if (!crosshairMoveBox.HasValue || mapScale <= 0f)
		{
			return position;
		}
		FVector2D val = GeographUiUtil.WorldToMapUi(crosshairMoveBox.Value.Item1.X, crosshairMoveBox.Value.Item1.Y);
		FVector2D val2 = GeographUiUtil.WorldToMapUi(crosshairMoveBox.Value.Item2.X, crosshairMoveBox.Value.Item2.Y);
		float num = Math.Min(val.X, val2.X);
		float num2 = Math.Max(val.X, val2.X);
		float num3 = Math.Min(val.Y, val2.Y);
		float num4 = Math.Max(val.Y, val2.Y);
		float num5 = CrosshairScreenAnchor.X - num2 * mapScale;
		float num6 = CrosshairScreenAnchor.X - num * mapScale;
		float num7 = CrosshairScreenAnchor.Y - num4 * mapScale;
		float num8 = CrosshairScreenAnchor.Y - num3 * mapScale;
		position.X = ((num5 > num6) ? ((double)((num5 + num6) / 2f)) : Math.Clamp(position.X, num5, num6));
		position.Y = ((num7 > num8) ? ((double)((num7 + num8) / 2f)) : Math.Clamp(position.Y, num7, num8));
		return position;
	}

	public override IEnumerable<string>? GetTileRange()
	{
		return null;
	}

	private void OnUiViewportSizeChanged()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		WorldMapUiEntity worldMapUiComponent = ExtraUiPanelComponent.WorldMapUiComponent;
		if (worldMapUiComponent != null)
		{
			worldMapUiComponent.ViewPortSize = LGuiExtension.GetUiViewportSize();
			ExpandMapInputArea();
		}
	}

	private void ExpandMapInputArea()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		WorldMapUiEntity worldMapUiComponent = ExtraUiPanelComponent.WorldMapUiComponent;
		UUIItem val = worldMapUiComponent?.Map?.GetRootItem();
		(GeographVector2DInt, GeographVector2DInt)? crosshairMoveBox = ActivityGeographConfig.Instance.GetCrosshairMoveBox(CurrentLevelId);
		if (worldMapUiComponent == null || val == null || !((UnrealObject)val).IsValid() || !crosshairMoveBox.HasValue)
		{
			return;
		}
		float defaultMapScale = GetDefaultMapScale();
		float num = ((defaultMapScale > 0f) ? (GetMinMapScale() / defaultMapScale) : 0f);
		FVector2D viewPortSize = worldMapUiComponent.ViewPortSize;
		if (!(num <= 0f) && !(viewPortSize.X <= 0f) && !(viewPortSize.Y <= 0f))
		{
			FVector2D val2 = GeographUiUtil.WorldToMapUi(crosshairMoveBox.Value.Item1.X, crosshairMoveBox.Value.Item1.Y);
			FVector2D val3 = GeographUiUtil.WorldToMapUi(crosshairMoveBox.Value.Item2.X, crosshairMoveBox.Value.Item2.Y);
			float num2 = Math.Min(val2.X, val3.X);
			float num3 = Math.Max(val2.X, val3.X);
			float num4 = Math.Min(val2.Y, val3.Y);
			float num5 = Math.Max(val2.Y, val3.Y);
			float num6 = viewPortSize.X / 2f;
			float num7 = viewPortSize.Y / 2f;
			float num8 = Math.Max(num3 + (num6 - CrosshairScreenAnchor.X) / num, 0f - num2 + (num6 + CrosshairScreenAnchor.X) / num);
			float num9 = Math.Max(num5 + (num7 - CrosshairScreenAnchor.Y) / num, 0f - num4 + (num7 + CrosshairScreenAnchor.Y) / num);
			num8 = (float)Math.Ceiling(num8 / 850f) * 850f;
			num9 = (float)Math.Ceiling(num9 / 850f) * 850f;
			if (!OriginalMapRootSize.HasValue || !IsMapRootExpanded(val))
			{
				OriginalMapRootSize = new FVector2D(val.GetWidth(), val.GetHeight());
			}
			float num10 = Math.Max(OriginalMapRootSize.Value.X, num8 * 2f);
			float num11 = Math.Max(OriginalMapRootSize.Value.Y, num9 * 2f);
			if (Math.Abs(val.GetWidth() - num10) > 0.01f)
			{
				val.SetWidth(num10);
			}
			if (Math.Abs(val.GetHeight() - num11) > 0.01f)
			{
				val.SetHeight(num11);
			}
			ExpandedMapRootSize = new FVector2D(num10, num11);
		}
	}

	private void RestoreMapInputArea()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ExtraUiPanelComponent.WorldMapUiComponent?.Map?.GetRootItem();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			Nullable originalMapRootSize = OriginalMapRootSize;
			if (originalMapRootSize.HasValue)
			{
				FVector2D valueOrDefault = originalMapRootSize.GetValueOrDefault();
				if (IsMapRootExpanded(val))
				{
					val.SetWidth(valueOrDefault.X);
					val.SetHeight(valueOrDefault.Y);
				}
			}
		}
		OriginalMapRootSize = null;
		ExpandedMapRootSize = null;
	}

	private bool IsMapRootExpanded(UUIItem root)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable expandedMapRootSize = ExpandedMapRootSize;
		if (expandedMapRootSize.HasValue)
		{
			FVector2D valueOrDefault = expandedMapRootSize.GetValueOrDefault();
			if (Math.Abs(root.GetWidth() - valueOrDefault.X) < 0.01f)
			{
				return Math.Abs(root.GetHeight() - valueOrDefault.Y) < 0.01f;
			}
		}
		return false;
	}

	public override void SetOpenParam(object? openParam)
	{
		base.OpenParam = openParam;
		CurrentLevelId = (openParam as ActivityGeographDefine.GeographMapEntrancePanelParam)?.LevelId ?? 0;
	}

	public override void OnHandleShowParam(object? param = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (param is ActivityGeographDefine.GeographMapEntrancePanelParam panelParam)
		{
			UniTaskExtensions.Forget(SwitchLevelAsync(panelParam));
		}
	}

	public UniTask SwitchLevelAsync(ActivityGeographDefine.GeographMapEntrancePanelParam panelParam)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (panelParam.LevelId == 0)
		{
			return UniTask.CompletedTask;
		}
		int currentLevelId = CurrentLevelId;
		SetOpenParam(panelParam);
		if (currentLevelId == CurrentLevelId)
		{
			ExtraUiPanelComponent.RefreshDragAndScaleParam();
			ExpandMapInputArea();
			ExtraUiPanelComponent.RefreshExtraMark();
			ApplyFullFog();
			FocusInitialPosition();
			ExtraUiPanelComponent.UpdateMarkItems();
			return UniTask.CompletedTask;
		}
		RemoveStaleAnswerTempMarks(CurrentLevelId);
		RemoveAnswerTempMark(currentLevelId);
		ResetLevelLocalState();
		return RefreshAfterLevelSwitchAsync();
	}

	public void PrepareLevel(ActivityGeographDefine.GeographMapEntrancePanelParam panelParam)
	{
		if (panelParam.LevelId != 0 && panelParam.LevelId != CurrentLevelId)
		{
			int currentLevelId = CurrentLevelId;
			SetOpenParam(panelParam);
			RemoveStaleAnswerTempMarks(CurrentLevelId);
			RemoveAnswerTempMark(currentLevelId);
			ResetLevelLocalState();
		}
	}

	public void ClearLevelContent()
	{
		LevelVersion++;
		IsLevelContentCleared = true;
		HideHintRangeIndicators();
		AnswerMapPosition = null;
		AnswerPointItem?.SetUiActive(visibility: false);
		CloseTips(null, playSequence: false);
		DestroyAllHintMarkers();
		ZoneRangeItem?.SetVisible(visible: false);
		ResetZoneRangePromptState();
		foreach (GeographGuessPointItem item in GuessPointPool)
		{
			item.SetUiActive(visibility: false);
		}
		GuessPointMapPositions.Clear();
		GuessPointShowAnswerLine.Clear();
		ExtraUiPanelComponent.RefreshExtraMark();
		ExtraUiPanelComponent.UpdateMarkItems();
	}

	private void ResetLevelLocalState()
	{
		LevelVersion++;
		IsLevelContentCleared = true;
		HideHintRangeIndicators();
		FocusedHintStage = 0;
		FocusingHintStage = 0;
		PendingOpenHintStage = 0;
		SetAimChecked(isChecked: false);
		AnswerMapPosition = null;
		WasAnswerRevealed = IsAnswerRevealed;
		AnswerPointItem?.SetUiActive(visibility: false);
		CloseTips(null, playSequence: false);
		DestroyAllHintMarkers();
		ZoneRangeItem?.SetVisible(visible: false);
		ResetZoneRangePromptState();
	}

	private void DestroyAllHintMarkers()
	{
		foreach (KeyValuePair<int, GeographHintMarkerItem> hintMarker in HintMarkers)
		{
			hintMarker.Value.Destroy();
		}
		HintMarkers.Clear();
	}

	private void RefreshZoneRangeOnMapChanged()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshZoneRangeAsync());
	}

	[AsyncStateMachine(typeof(_003CRefreshZoneRangeAsync_003Ed__106))]
	private UniTask RefreshZoneRangeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshZoneRangeAsync_003Ed__106 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshZoneRangeAsync_003Ed__106>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FocusZoneRange(GeographVector2DInt centerWorld)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = GeographUiUtil.WorldToMapUi(centerWorld.X, centerWorld.Y);
		MoveComponent?.PushMapByUiPosition(Vector.Create((double)val.X, (double)val.Y, 0.0));
	}

	private void ShowZoneRangePrompt(int index, int reachedCount)
	{
		if (!IsPanelDestroyed && !IsZoneRangePromptOpening && IsGeographPanelShowing)
		{
			IsZoneRangePromptOpening = true;
			ZoneRangePromptedCount = reachedCount;
			int levelId = CurrentLevelId;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WeaponLevelUpThreeCondition)
			{
				CustomContentText = (ConfigMultiTextLang.GetLocalTextNew("Geograph_HintCircleConfirm", (string)null) ?? "Geograph_HintCircleConfirm"),
				IsEscViewTriggerCallBack = true
			};
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				OnZoneRangePromptDecided(levelId, index, accepted: false);
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				OnZoneRangePromptDecided(levelId, index, accepted: true);
			};
			confirmBoxDataNew.SetCloseFunction(() =>
			{
				IsZoneRangePromptOpening = false;
			});
			if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
			{
				IsZoneRangePromptOpening = false;
			}
		}
	}

	private void OnZoneRangePromptDecided(int levelId, int index, bool accepted)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		IsZoneRangePromptOpening = false;
		if (!IsPanelDestroyed && levelId == CurrentLevelId)
		{
			ShouldFocusZoneRange = accepted;
			if (accepted)
			{
				ActivityGeographModel.Instance.SetHintCircleConfirmedIndex(CurrentLevelId, index);
			}
			UniTaskExtensions.Forget(RefreshZoneRangeAsync());
		}
	}

	private void ResetZoneRangePromptState()
	{
		ZoneRangePromptedCount = -1;
		HasCapturedZoneRangeBaseline = false;
		IsZoneRangePromptOpening = false;
		ShouldFocusZoneRange = false;
	}

	private int GetReachedHintCircleCount()
	{
		int hintCircleFrequency = ActivityGeographConfig.Instance.GetHintCircleFrequency(CurrentLevelId);
		if (hintCircleFrequency <= 0)
		{
			return 0;
		}
		return (ActivityGeographModel.Instance.GetLevel(CurrentLevelId)?.GuessCount ?? 0) / hintCircleFrequency;
	}

	private void RemoveAnswerTempMark(int levelId)
	{
		if (levelId != 0)
		{
			GeographAnswer answer = ActivityGeographModel.Instance.GetAnswer(levelId);
			if (answer != null && answer.MapMarkId != 0)
			{
				MapModel.Instance.RemovePendingAddTempMapMark(answer.MapMarkId);
				EventSystem.Instance.Emit(EEventName.RemoveMapMark, EMarkType.GeographAnswer, answer.MapMarkId);
			}
		}
	}

	private void RemoveStaleAnswerTempMarks(int keepLevelId)
	{
		HashSet<int> pendingAddTempMapMarkList = MapModel.Instance.GetPendingAddTempMapMarkList();
		if (pendingAddTempMapMarkList == null || pendingAddTempMapMarkList.Count == 0)
		{
			return;
		}
		bool flag = ActivityGeographModel.Instance.IsGuessCompleted(keepLevelId);
		List<int> list = new List<int>();
		foreach (int item in pendingAddTempMapMarkList)
		{
			int levelIdByAnswerMarkId = ActivityGeographModel.Instance.GetLevelIdByAnswerMarkId(item);
			if (levelIdByAnswerMarkId != 0 && !((levelIdByAnswerMarkId == keepLevelId) & flag))
			{
				list.Add(item);
			}
		}
		foreach (int item2 in list)
		{
			MapModel.Instance.RemovePendingAddTempMapMark(item2);
			EventSystem.Instance.Emit(EEventName.RemoveMapMark, EMarkType.GeographAnswer, item2);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAfterLevelSwitchAsync_003Ed__114))]
	private UniTask RefreshAfterLevelSwitchAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAfterLevelSwitchAsync_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAfterLevelSwitchAsync_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool GetIsEnableMapScale()
	{
		if (!IsMapMoving)
		{
			return !IsTipsOpening;
		}
		return false;
	}

	public override bool GetIsEnableDragInertia()
	{
		return false;
	}

	public override bool GetIsEnableMapCursorButton()
	{
		return !IsTipsOpening;
	}

	public override bool OnPointerDrag(Vector2D delta)
	{
		if (IsMapMoving)
		{
			return true;
		}
		CloseTips();
		return true;
	}

	public override bool OnClickEmpty(Vector2D clickedPosition)
	{
		if (IsMapMoving)
		{
			return true;
		}
		if (TryClickOwnPoint(clickedPosition))
		{
			return true;
		}
		if (IsTipsOpening)
		{
			CloseTips();
			return true;
		}
		if (!IsAnswerRevealed)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Geograph_Map_DragTip");
		}
		return true;
	}

	public override ClickMarkItemRet OnClickMarkItem(MarkItem clickedItem)
	{
		if (!IsMapMoving && IsAnswerRevealed && IsAnswerMark(clickedItem))
		{
			FocusAnswerAndShowTips();
		}
		return new ClickMarkItemRet
		{
			IsExtraUiLogic = true,
			IsNeedSelected = false
		};
	}

	public override bool CanClickMarkToFocus(MarkItem clickedItem)
	{
		return IsAnswerMark(clickedItem);
	}

	public override bool OnClickMarks(List<MarkItem> clickedItems, Vector2D clickedPosition)
	{
		if (IsMapMoving)
		{
			return true;
		}
		foreach (MarkItem clickedItem in clickedItems)
		{
			if (IsAnswerRevealed && IsAnswerMark(clickedItem))
			{
				FocusAnswerAndShowTips();
				return true;
			}
		}
		CloseTips();
		return true;
	}

	private bool IsAnswerMark(MarkItem item)
	{
		GeographAnswer answer = ActivityGeographModel.Instance.GetAnswer(CurrentLevelId);
		if (answer != null && item.MarkType == EMarkType.GeographAnswer)
		{
			return item.MarkId == answer.MapMarkId;
		}
		return false;
	}

	private bool TryClickOwnPoint(Vector2D clickedPosition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = MapPositionToScreenAnchor(new FVector2D((float)clickedPosition.X, (float)clickedPosition.Y));
		if (!val.HasValue)
		{
			return false;
		}
		if (IsAnswerRevealed && AnswerPointItem != null && AnswerMapPosition.HasValue && IsAnchorHit(val.Value, AnswerPointItem.DisplayAnchor))
		{
			FocusAnswerAndShowTips();
			return true;
		}
		int num = 2500;
		int num2 = 0;
		float num3 = float.MaxValue;
		foreach (GeographHintMarkerItem value in HintMarkers.Values)
		{
			if (ActivityGeographModel.Instance.IsHintOpened(CurrentLevelId, value.Stage))
			{
				float num4 = val.Value.X - value.DisplayAnchor.X;
				float num5 = val.Value.Y - value.DisplayAnchor.Y;
				float num6 = num4 * num4 + num5 * num5;
				if (!(num6 > (float)num) && !(num6 >= num3))
				{
					num3 = num6;
					num2 = value.Stage;
				}
			}
		}
		if (num2 == 0)
		{
			return false;
		}
		FocusHint(num2);
		return true;
	}

	private static bool IsAnchorHit(FVector2D clickedAnchor, FVector2D pointAnchor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float num = clickedAnchor.X - pointAnchor.X;
		float num2 = clickedAnchor.Y - pointAnchor.Y;
		return num * num + num2 * num2 <= 2500f;
	}

	private void InitZoomButton()
	{
		UUIButtonComponent button = GetButton(3);
		if (button != null)
		{
			ZoomInButton = new LongPressButton(button, (float _) =>
			{
				OnZoom(0.1f);
			});
		}
		UUIButtonComponent button2 = GetButton(4);
		if (button2 != null)
		{
			ZoomOutButton = new LongPressButton(button2, (float _) =>
			{
				OnZoom(-0.1f);
			});
		}
	}

	private void OnZoom(float delta)
	{
		if (!IsMapMoving)
		{
			AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
			EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, delta, EMapScaleSetType.ZoomButton);
		}
	}

	private void OnMapPositionChanged()
	{
		UpdateHintFocusingState();
		UpdateHintFocus();
		UpdateAimState();
		RefreshCrosshairAndSubmitState();
		RefreshGuessPointScreenPositions();
		RefreshHintMarkerScreenPositions();
		RefreshHorizonScale();
	}

	private Nullable GetCrosshairAimedMapPosition()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		WorldMapMoveComponent moveComponent = MoveComponent;
		if (moveComponent == null)
		{
			return null;
		}
		float mapScale = moveComponent.MapScale;
		if (mapScale <= 0f)
		{
			return null;
		}
		Vector2D mapUiPosition = moveComponent.MapUiPosition;
		return new FVector2D((float)(((double)CrosshairScreenAnchor.X - mapUiPosition.X) / (double)mapScale), (float)(((double)CrosshairScreenAnchor.Y - mapUiPosition.Y) / (double)mapScale));
	}

	private Nullable MapPositionToScreenAnchor(FVector2D mapLocalPosition)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		WorldMapMoveComponent moveComponent = MoveComponent;
		if (moveComponent == null)
		{
			return null;
		}
		float mapScale = moveComponent.MapScale;
		Vector2D mapUiPosition = moveComponent.MapUiPosition;
		return new FVector2D((float)((double)(mapLocalPosition.X * mapScale) + mapUiPosition.X), (float)((double)(mapLocalPosition.Y * mapScale) + mapUiPosition.Y));
	}

	private void RefreshGuessPointScreenPositions()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (AnswerPointItem != null && AnswerMapPosition.HasValue)
		{
			Nullable val = MapPositionToScreenAnchor(AnswerMapPosition.Value);
			(float, float, float, float)? outOfScreenRect = GetOutOfScreenRect();
			if (val.HasValue && outOfScreenRect.HasValue)
			{
				flag = AnswerPointItem.SetPositionClampToRect(val.Value, outOfScreenRect.Value.Item1, outOfScreenRect.Value.Item2, outOfScreenRect.Value.Item3, outOfScreenRect.Value.Item4);
			}
		}
		for (int i = 0; i < GuessPointPool.Count && i < GuessPointMapPositions.Count; i++)
		{
			Nullable val2 = MapPositionToScreenAnchor(GuessPointMapPositions[i]);
			if (!val2.HasValue)
			{
				continue;
			}
			GuessPointPool[i].SetPosition(val2.Value);
			Nullable answerLine = null;
			if (GuessPointShowAnswerLine[i] && AnswerMapPosition.HasValue)
			{
				Nullable val3 = MapPositionToScreenAnchor(AnswerMapPosition.Value);
				if (val3.HasValue)
				{
					answerLine = new FVector2D(val3.Value.X - val2.Value.X, val3.Value.Y - val2.Value.Y);
				}
			}
			GuessPointPool[i].SetAnswerLine(answerLine);
			GuessPointPool[i].SetAnswerLineFadeVisible(!flag);
		}
	}

	private Nullable GetContentHalfSize()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(16);
		if (item == null)
		{
			return null;
		}
		return new FVector2D(item.GetWidth() * 0.5f, item.GetHeight() * 0.5f);
	}

	private (float MinX, float MaxX, float MinY, float MaxY)? GetOutOfScreenRect()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Nullable contentHalfSize = GetContentHalfSize();
		if (!contentHalfSize.HasValue)
		{
			return null;
		}
		float num = contentHalfSize.Value.X * 2f * 20f / 100f;
		float num2 = contentHalfSize.Value.Y * 2f * 20f / 100f;
		return (0f - contentHalfSize.Value.X + num, contentHalfSize.Value.X - num, 0f - contentHalfSize.Value.Y + num2, contentHalfSize.Value.Y - num2);
	}

	private void RefreshTargetPhoto()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		IsLevelContentCleared = false;
		RefreshHintRangeIndicators();
		string targetPhotoPath = ActivityGeographConfig.Instance.GetTargetPhotoPath(CurrentLevelId);
		TrySetTextureByPath(targetPhotoPath, ThumbnailTexture, null, (bool _) =>
		{
			RefreshHintRangeIndicators();
		});
		TrySetTextureByPath(targetPhotoPath, GetTexture(21), null, (bool _) =>
		{
			RefreshHintRangeIndicators();
		});
		int targetPhotoYaw = ActivityGeographConfig.Instance.GetTargetPhotoYaw(CurrentLevelId);
		UUIItem? compassArrow = CompassArrow;
		if (compassArrow != null)
		{
			FRotator val = new FRotator(0f, (float)(-targetPhotoYaw), 0f);
			compassArrow.SetUIRelativeRotation(ref val);
		}
	}

	private void RefreshHintRangeIndicators()
	{
		if (IsPanelDestroyed || IsLevelContentCleared)
		{
			return;
		}
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		GeographLevel level = instance.GetLevel(CurrentLevelId);
		if (level != null)
		{
			foreach (GeographHint usedHint in level.UsedHints)
			{
				if (instance.IsHintOpened(CurrentLevelId, usedHint.Stage))
				{
					HintRangeIndicators.TryGetValue(usedHint.Stage, out (UUIItem, UUIItem) value);
					Dictionary<int, (UUIItem? Thumbnail, UUIItem? Preview)> hintRangeIndicators = HintRangeIndicators;
					int stage = usedHint.Stage;
					var (val, _) = value;
					UUIItem? item;
					if (val != null && ((UnrealObject)val).IsValid())
					{
						(item, _) = value;
					}
					else
					{
						item = CopyHintRangeIndicator(TargetPreview?.AimAreaTemplate, TargetPreview?.AreaList, usedHint.Stage);
					}
					UUIItem item2 = value.Item2;
					hintRangeIndicators[stage] = (item, (UUIItem)((item2 != null && ((UnrealObject)item2).IsValid()) ? ((object)value.Item2) : ((object)CopyHintRangeIndicator(GetItem(22), GetItem(24), usedHint.Stage))));
				}
			}
		}
		UUITexture texture = GetTexture(21);
		foreach (var (stage2, tuple4) in HintRangeIndicators)
		{
			(GeographVector2DInt, GeographVector2DInt)? rect = (instance.IsHintOpened(CurrentLevelId, stage2) ? ActivityGeographConfig.Instance.GetHintPhotoRect(CurrentLevelId, stage2) : (((GeographVector2DInt, GeographVector2DInt)?)null));
			GeographUiUtil.PlaceRectOnTexture(tuple4.Item1, ThumbnailTexture, rect);
			GeographUiUtil.PlaceRectOnTexture(tuple4.Item2, texture, rect);
		}
	}

	private static UUIItem? CopyHintRangeIndicator(UUIItem? template, UUIItem? parent, int stage)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (template == null || !((UnrealObject)template).IsValid() || parent == null || !((UnrealObject)parent).IsValid())
		{
			return null;
		}
		UUIItem val = LguiUtil.Instance.CopyItem(template, (USceneComponent?)(object)parent);
		val.SetUIActive(false);
		ULGUIComponentsRegistry? componentsRegistry = LguiUtil.Instance.GetComponentsRegistry(((UActorComponent)val).GetOwner());
		object obj;
		if (componentsRegistry == null)
		{
			obj = null;
		}
		else
		{
			AActor val2 = componentsRegistry.Components.Get(1);
			obj = ((val2 != null) ? val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
		}
		object obj2 = ((obj is UUIText) ? obj : null);
		if (obj2 != null)
		{
			((UUIText)obj2).SetText(stage.ToString(), true);
		}
		return val;
	}

	private void HideHintRangeIndicators()
	{
		foreach (var value in HintRangeIndicators.Values)
		{
			var (val, _) = value;
			if (val != null)
			{
				val.SetUIActive(false);
			}
			UUIItem? item = value.Preview;
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void DestroyHintRangeIndicators()
	{
		foreach (var value in HintRangeIndicators.Values)
		{
			DestroyHintRangeIndicator(value.Thumbnail);
			DestroyHintRangeIndicator(value.Preview);
		}
		HintRangeIndicators.Clear();
	}

	private static void DestroyHintRangeIndicator(UUIItem? indicator)
	{
		AActor val = ((indicator != null && ((UnrealObject)indicator).IsValid()) ? ((UActorComponent)indicator).GetOwner() : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(val, true);
		}
	}

	private void RefreshInfoTexts()
	{
		GeographLevel level = ActivityGeographModel.Instance.GetLevel(CurrentLevelId);
		UUIText? text = GetText(9);
		if (text != null)
		{
			text.SetText((level?.GuessCount ?? 0).ToString(), true);
		}
		UUIText? text2 = GetText(7);
		if (text2 != null)
		{
			text2.SetText((level?.BestScore ?? 0).ToString(), true);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshGuessPointsAsync_003Ed__145))]
	private UniTask RefreshGuessPointsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshGuessPointsAsync_003Ed__145 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshGuessPointsAsync_003Ed__145>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshAnswerPointAsync_003Ed__146))]
	private UniTask RefreshAnswerPointAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAnswerPointAsync_003Ed__146 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAnswerPointAsync_003Ed__146>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static float GetGuessPointAlpha(int index, int count)
	{
		if (count <= 1)
		{
			return 1f;
		}
		int num = 9;
		int num2 = Math.Clamp(count - 1 - index, 0, num);
		return 1f - 0.75f * (float)num2 / (float)num;
	}

	[AsyncStateMachine(typeof(_003CEnsureGuessPointPoolSizeAsync_003Ed__148))]
	private UniTask EnsureGuessPointPoolSizeAsync(int size)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureGuessPointPoolSizeAsync_003Ed__148 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.size = size;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureGuessPointPoolSizeAsync_003Ed__148>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCrosshairAndSubmitState()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(!IsAnswerRevealed);
		}
		if (SubmitButtonItem == null)
		{
			return;
		}
		if (IsAnswerRevealed)
		{
			SubmitButtonItem.SetEnableClick(state: true);
			SubmitButtonItem.TrySetLocalTextNew("Geograph_Level_Photo");
			return;
		}
		SubmitButtonItem.TrySetLocalTextNew("Geograph_Level_Submit");
		Nullable crosshairAimedMapPosition = GetCrosshairAimedMapPosition();
		if (!crosshairAimedMapPosition.HasValue || IsCrosshairSnappedOnHint())
		{
			SubmitButtonItem.SetEnableClick(state: false);
			return;
		}
		GeographPoint lastGuess = ActivityGeographModel.Instance.GetLastGuess(CurrentLevelId);
		(int, int) tuple = GeographUiUtil.MapUiToWorld(crosshairAimedMapPosition.Value.X, crosshairAimedMapPosition.Value.Y);
		bool enableClick = lastGuess == null || lastGuess.X != tuple.Item1 || lastGuess.Y != tuple.Item2;
		SubmitButtonItem.SetEnableClick(enableClick);
	}

	private bool IsCrosshairSnappedOnHint()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		foreach (GeographHintMarkerItem value in HintMarkers.Values)
		{
			if (!ActivityGeographModel.Instance.IsHintOpened(CurrentLevelId, value.Stage))
			{
				continue;
			}
			Nullable val = MapPositionToScreenAnchor(value.MapPosition);
			if (val.HasValue)
			{
				float num = val.Value.X - CrosshairScreenAnchor.X;
				float num2 = val.Value.Y - CrosshairScreenAnchor.Y;
				if (num * num + num2 * num2 <= 4f)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsCrosshairOnAnswerMark()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!AnswerMapPosition.HasValue)
		{
			return false;
		}
		Nullable val = MapPositionToScreenAnchor(AnswerMapPosition.Value);
		if (!val.HasValue)
		{
			return false;
		}
		float num = val.Value.X - CrosshairScreenAnchor.X;
		float num2 = val.Value.Y - CrosshairScreenAnchor.Y;
		return num * num + num2 * num2 <= 2500f;
	}

	private void OnClickSubmit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (IsAnswerRevealed)
		{
			FocusAnswerAndShowTips();
			return;
		}
		Nullable crosshairAimedMapPosition = GetCrosshairAimedMapPosition();
		if (crosshairAimedMapPosition.HasValue)
		{
			(int, int) tuple = GeographUiUtil.MapUiToWorld(crosshairAimedMapPosition.Value.X, crosshairAimedMapPosition.Value.Y);
			ActivityGeographController.Instance.SubmitGuess(CurrentLevelId, tuple.Item1, tuple.Item2);
		}
	}

	private void OnLevelUpdate(int levelId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (levelId == CurrentLevelId)
		{
			RefreshInfoTexts();
			UniTaskExtensions.Forget(RefreshGuessPointsAsync());
			RefreshCrosshairAndSubmitState();
			RefreshHintList();
			UniTaskExtensions.Forget(RefreshHintMarkersAsync());
			UniTaskExtensions.Forget(RefreshZoneRangeAsync());
			if (IsAnswerRevealed && !WasAnswerRevealed)
			{
				UniTaskExtensions.Forget(PlayAnswerRevealAsync());
			}
			WasAnswerRevealed = IsAnswerRevealed;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayAnswerRevealAsync_003Ed__154))]
	private UniTask PlayAnswerRevealAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAnswerRevealAsync_003Ed__154 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAnswerRevealAsync_003Ed__154>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWorldMapExtraUiOpened(EWorldMapExtraUiPanelName panelName)
	{
		if (panelName == PanelName)
		{
			FocusInitialPosition();
		}
	}

	private void OnMapFogFullUpdate(IReadOnlyDictionary<int, bool> openAreaIds)
	{
		ApplyFullFog();
	}

	private void OnWorldMapExtraUiClosed(EWorldMapExtraUiPanelName panelName)
	{
		if (panelName != PanelName)
		{
			ApplyFullFog();
			if (ExtraUiPanelComponent.CurrentPanel == this)
			{
				ExpandMapInputArea();
			}
		}
	}

	private void ApplyFullFog()
	{
		if (IsPanelDestroyed)
		{
			return;
		}
		MapTileMgr mapTileMgr = ExtraUiPanelComponent.WorldMapUiComponent?.Map?.MapTileMgr;
		if (mapTileMgr == null)
		{
			return;
		}
		HashSet<int> allFogIds = GetAllFogIds();
		if (allFogIds.Count == 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)124, "[GeographMapEntrancePanel] 迷雾全开失败：迷雾Id集合为空，保持原迷雾状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(allFogIds);
		Dictionary<int, bool> allUnlockedFogs = MapModel.Instance.GetAllUnlockedFogs();
		if (allUnlockedFogs != null)
		{
			foreach (var (item, _) in allUnlockedFogs)
			{
				hashSet.Add(item);
			}
		}
		mapTileMgr.OpenFogSet = hashSet;
		mapTileMgr.UpdateOpenArea();
	}

	private HashSet<int> GetAllFogIds()
	{
		if (AllFogIds != null)
		{
			return AllFogIds;
		}
		if (DtAreaToMaskCode == null)
		{
			DtAreaToMaskCode = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/PathLine/FogLine/DT_AreaToMaskCode.DT_AreaToMaskCode", "Ui.MapUi");
		}
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(DtAreaToMaskCode, list);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (string item in list)
		{
			if (int.TryParse(item, out var result))
			{
				hashSet.Add(result);
			}
		}
		if (hashSet.Count > 0)
		{
			AllFogIds = hashSet;
		}
		return hashSet;
	}

	private void FocusInitialPosition()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		ExpandMapInputArea();
		ClearAreaMultiMapFloor();
		if (IsAnswerRevealed)
		{
			FocusAnswerPosition(useTween: false);
			ShowTips();
			return;
		}
		GeographVector2DInt? defaultOpenPoint = ActivityGeographConfig.Instance.GetDefaultOpenPoint(CurrentLevelId);
		if (defaultOpenPoint.HasValue)
		{
			FVector2D val = GeographUiUtil.WorldToMapUi(defaultOpenPoint.Value.X, defaultOpenPoint.Value.Y);
			MoveComponent?.PushMapByUiPosition(Vector.Create((double)val.X, (double)val.Y, 0.0), bUseTween: false);
			Nullable crosshairAimedMapPosition = GetCrosshairAimedMapPosition();
			(int, int) tuple = ((!crosshairAimedMapPosition.HasValue) ? default((int, int)) : GeographUiUtil.MapUiToWorld(crosshairAimedMapPosition.Value.X, crosshairAimedMapPosition.Value.Y));
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("levelId", CurrentLevelId);
			buffer[1] = ("configWorld", $"{defaultOpenPoint.Value.X},{defaultOpenPoint.Value.Y}");
			buffer[2] = ("targetUi", $"{val.X},{val.Y}");
			buffer[3] = ("mapScale", MoveComponent?.MapScale);
			buffer[4] = ("aimedWorld", (!crosshairAimedMapPosition.HasValue) ? "null" : $"{tuple.Item1},{tuple.Item2}");
			instance.Info((ELogModule)202, (ELogAuthor)124, "图寻地图初始聚焦", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void ClearAreaMultiMapFloor()
	{
		WorldMapMultiFloorComponent worldMapMultiFloorComponent = ExtraUiPanelComponent.WorldMapUiComponent?.MultiFloorComponent;
		if (worldMapMultiFloorComponent != null)
		{
			WorldMapModel.Instance.IsMultiMapVisible = false;
			if (WorldMapModel.Instance.WorldMapCurrentMultiMapId.HasValue)
			{
				worldMapMultiFloorComponent.DeSelectMultiMapFloor(playSubMapTween: false);
			}
		}
	}

	private bool FocusAnswerPosition(bool useTween)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		GeographAnswer answer = ActivityGeographModel.Instance.GetAnswer(CurrentLevelId);
		if (answer == null || MoveComponent == null)
		{
			return false;
		}
		FVector2D val = GeographUiUtil.WorldToMapUi(answer.X, answer.Y);
		Vector uiPosition = Vector.Create((double)val.X, (double)val.Y, 0.0);
		if (useTween)
		{
			MoveComponent.PushMapByUiPositionWithScale(uiPosition, WorldMapModel.Instance.MapScaleMax);
		}
		else
		{
			MoveComponent.PushMapByUiPosition(uiPosition, bUseTween: false);
		}
		return true;
	}

	private void FocusAnswerAndShowTips()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		EnsureAnswerMarkCreated();
		if (FocusAnswerPosition(useTween: true))
		{
			UniTaskExtensions.Forget(ShowTipsNextFrameAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CShowTipsNextFrameAsync_003Ed__164))]
	private UniTask ShowTipsNextFrameAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowTipsNextFrameAsync_003Ed__164 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowTipsNextFrameAsync_003Ed__164>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickEnlargeTargetPhoto()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(true);
			IsPreviewPopupClosing = false;
			PlayMapSequence("PopupIn");
			RefreshHintRangeIndicators();
			UniTaskExtensions.Forget(RefreshHintRangeIndicatorsNextFrameAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshHintRangeIndicatorsNextFrameAsync_003Ed__166))]
	private UniTask RefreshHintRangeIndicatorsNextFrameAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshHintRangeIndicatorsNextFrameAsync_003Ed__166 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshHintRangeIndicatorsNextFrameAsync_003Ed__166>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickClosePreviewPopup()
	{
		UUIItem item = GetItem(19);
		if (item != null)
		{
			if (MapSequencePlayer != null && GeographUiNodeUtil.HasSequence(GetRootItem(), "PopupOut"))
			{
				IsPreviewPopupClosing = true;
				MapSequencePlayer.PlaySequencePurely("PopupOut");
			}
			else
			{
				IsPreviewPopupClosing = false;
				item.SetUIActive(false);
			}
		}
	}

	private void OnToggleShowMark(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		if (flag != IsShowingMapMarks)
		{
			IsShowingMapMarks = flag;
			ActivityGeographModel.Instance.IsShowingMapMarks = flag;
			ExtraUiPanelComponent.RefreshExtraMark();
			ExtraUiPanelComponent.UpdateMarkItems();
		}
	}

	private void RefreshHintList()
	{
		RefreshHintToggle(13, 1);
		RefreshHintToggle(14, 2);
	}

	private void RefreshHintToggle(int component, int stage)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(component);
		if (extendToggle != null)
		{
			EToggleState val = (ActivityGeographModel.Instance.IsHintUnlocked(CurrentLevelId, stage) ? ((EToggleState)(ActivityGeographModel.Instance.IsHintOpened(CurrentLevelId, stage) ? 1 : 2)) : ((EToggleState)0));
			((UUISelectableComponent)extendToggle).SetSelfInteractive(true);
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnClickHint(int stage)
	{
		RefreshHintList();
		if (!ActivityGeographModel.Instance.IsHintUnlocked(CurrentLevelId, stage))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Geograph_Hint_LockedTip", ActivityGeographConfig.Instance.GetHintUnlockGuessCount(CurrentLevelId, stage));
			return;
		}
		if (ActivityGeographModel.Instance.IsHintUsed(CurrentLevelId, stage))
		{
			ToggleHint(stage);
			return;
		}
		ActivityGeographController.Instance.UseHint(CurrentLevelId, stage, () =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			PendingOpenHintStage = stage;
			RefreshHintList();
			UniTaskExtensions.Forget(RefreshHintMarkersAsync());
		});
	}

	[AsyncStateMachine(typeof(_003CRefreshHintMarkersAsync_003Ed__172))]
	private UniTask RefreshHintMarkersAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshHintMarkersAsync_003Ed__172 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshHintMarkersAsync_003Ed__172>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryConsumePendingOpenHint()
	{
		if (PendingOpenHintStage != 0 && HintMarkers.ContainsKey(PendingOpenHintStage))
		{
			int pendingOpenHintStage = PendingOpenHintStage;
			PendingOpenHintStage = 0;
			OpenHint(pendingOpenHintStage);
		}
	}

	private void RefreshHintMarkerScreenPositions()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		(float, float, float, float)? outOfScreenRect = GetOutOfScreenRect();
		if (!outOfScreenRect.HasValue)
		{
			return;
		}
		OpenedHintMarkers.Clear();
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		foreach (GeographHintMarkerItem value in HintMarkers.Values)
		{
			bool flag = instance.IsHintOpened(CurrentLevelId, value.Stage);
			value.SetHintVisible(flag);
			if (flag)
			{
				Nullable val = MapPositionToScreenAnchor(value.MapPosition);
				if (val.HasValue)
				{
					bool flag2 = value.SetPositionClampToRect(val.Value, outOfScreenRect.Value.Item1, outOfScreenRect.Value.Item2, outOfScreenRect.Value.Item3, outOfScreenRect.Value.Item4);
					value.SetCluePicVisible(!flag2);
					OpenedHintMarkers.Add(value);
				}
			}
		}
		UpdateHintMarkerLayerOrder();
	}

	private void UpdateHintMarkerLayerOrder()
	{
		if (OpenedHintMarkers.Count != 0)
		{
			OpenedHintMarkers.Sort((GeographHintMarkerItem a, GeographHintMarkerItem b) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				return a.DisplayAnchor.Y.CompareTo(b.DisplayAnchor.Y);
			});
			int num = GetPanelSubLayerOrder() + -2;
			for (int num2 = 0; num2 < OpenedHintMarkers.Count; num2++)
			{
				OpenedHintMarkers[num2].SetRootSubLayerOrder(num - num2);
			}
		}
	}

	private int GetPanelSubLayerOrder()
	{
		UUIItem? rootItem = RootItem;
		int? num;
		if (rootItem == null)
		{
			num = null;
		}
		else
		{
			ULGUICanvas renderCanvas = rootItem.GetRenderCanvas();
			num = ((renderCanvas != null) ? new int?(renderCanvas.GetSubLayerOrder()) : ((int?)null));
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	private void ToggleHint(int stage)
	{
		if (ActivityGeographModel.Instance.IsHintOpened(CurrentLevelId, stage))
		{
			CloseHint(stage);
		}
		else
		{
			OpenHint(stage);
		}
	}

	private void OpenHint(int stage)
	{
		ActivityGeographModel.Instance.SetHintOpened(CurrentLevelId, stage, opened: true);
		if (!HintMarkers.TryGetValue(stage, out GeographHintMarkerItem value))
		{
			PendingOpenHintStage = stage;
			RefreshHintOpenState();
		}
		else
		{
			PendingOpenHintStage = 0;
			FocusHintMarker(stage, value);
		}
	}

	private void FocusHint(int stage)
	{
		if (ActivityGeographModel.Instance.IsHintOpened(CurrentLevelId, stage) && HintMarkers.TryGetValue(stage, out GeographHintMarkerItem value))
		{
			PendingOpenHintStage = 0;
			FocusHintMarker(stage, value);
		}
	}

	private void FocusHintMarker(int stage, GeographHintMarkerItem marker)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (IsPreviewPopupOpen)
		{
			RefreshHintOpenState();
			return;
		}
		CloseTips();
		BeginHintFocus(stage);
		MoveComponent?.PushMapByUiPosition(Vector.Create((double)marker.MapPosition.X, (double)marker.MapPosition.Y, 0.0));
		RefreshHintOpenState();
	}

	private void CloseHint(int stage)
	{
		if (FocusingHintStage == stage)
		{
			FocusingHintStage = 0;
		}
		ActivityGeographModel.Instance.SetHintOpened(CurrentLevelId, stage, opened: false);
		RefreshHintOpenState();
	}

	private void BeginHintFocus(int stage)
	{
		FocusingHintStage = stage;
		FocusedHintStage = 0;
	}

	private void UpdateHintFocusingState()
	{
		if (FocusingHintStage != 0 && !IsMapMoving)
		{
			FocusingHintStage = 0;
		}
	}

	private int GetFocusedHintStage()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (FocusingHintStage != 0)
		{
			return 0;
		}
		ActivityGeographModel instance = ActivityGeographModel.Instance;
		float num = 2500f;
		int result = 0;
		float num2 = float.MaxValue;
		foreach (GeographHintMarkerItem value in HintMarkers.Values)
		{
			if (!instance.IsHintOpened(CurrentLevelId, value.Stage))
			{
				continue;
			}
			Nullable val = MapPositionToScreenAnchor(value.MapPosition);
			if (val.HasValue)
			{
				float num3 = val.Value.X - CrosshairScreenAnchor.X;
				float num4 = val.Value.Y - CrosshairScreenAnchor.Y;
				float num5 = num3 * num3 + num4 * num4;
				if (!(num5 > num) && !(num5 >= num2))
				{
					num2 = num5;
					result = value.Stage;
				}
			}
		}
		return result;
	}

	private void UpdateHintFocus()
	{
		int focusedHintStage = GetFocusedHintStage();
		if (focusedHintStage != FocusedHintStage)
		{
			FocusedHintStage = focusedHintStage;
		}
	}

	private void RefreshHintOpenState()
	{
		RefreshHintList();
		UpdateHintFocusingState();
		UpdateHintFocus();
		RefreshHintRangeIndicators();
		UpdateAimState();
		RefreshHintMarkerScreenPositions();
		RefreshCrosshairAndSubmitState();
	}
}
