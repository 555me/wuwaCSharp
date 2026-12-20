using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlCombineEnsureLineItem : UiPanelBase
{
	private enum EComponents
	{
		BtnCombine,
		ContentLine,
		TemplateLine
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCombineButton_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineEnsureLineItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineEnsureLineItem dangoBrawlCombineEnsureLineItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlCombineEnsureLineItem.Button = new DangoBrawlCombineEnsureLineItemButton();
					UniTask val = dangoBrawlCombineEnsureLineItem.Button.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlCombineEnsureLineItem.GetItem(0)).GetOwner(), dangoBrawlCombineEnsureLineItem.ActData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCombineButton_003Ed__11>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlCombineEnsureLineItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlCombineEnsureLineItem dangoBrawlCombineEnsureLineItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (dangoBrawlCombineEnsureLineItem.OpenParam is ActivityDangoBrawlData actData)
					{
						dangoBrawlCombineEnsureLineItem.ActData = actData;
					}
					UniTask val = UniTask.WhenAll(new UniTask[1] { dangoBrawlCombineEnsureLineItem.CreateCombineButton() });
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
				UUIItem? item = dangoBrawlCombineEnsureLineItem.GetItem(2);
				if (item != null)
				{
					item.SetUIActive(false);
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

	private ActivityDangoBrawlData ActData;

	private DangoBrawlCombineLineCluster Cluster;

	private DangoBrawlCombineEnsureLineItemButton? Button;

	private readonly List<UUIItem> LinePool = new List<UUIItem>();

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

	public void Refresh(DangoBrawlCombineLineCluster cluster)
	{
		Cluster = cluster;
		RefreshButton();
		RefreshLines();
	}

	private Nullable GetItemLinkLguiPos(int uid)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (Cluster.UidToLgui.TryGetValue(uid, out var value))
		{
			return value;
		}
		return null;
	}

	private void SetChildLocalByLgui(UUIItem child, FVector2D lguiPos)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, "[CombineEnsureLine] SetChildLocalByLgui: RootItem invalid", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FVector lGUISpaceAbsolutePosition = RootItem.GetLGUISpaceAbsolutePosition();
		child.SetUIRelativeLocation(new FVector(lguiPos.X - lGUISpaceAbsolutePosition.X, lguiPos.Y - lGUISpaceAbsolutePosition.Y, 0f));
	}

	private static float CalcDistance(FVector2D a, FVector2D b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float num = b.X - a.X;
		float num2 = b.Y - a.Y;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	[AsyncStateMachine(typeof(_003CCreateCombineButton_003Ed__11))]
	private UniTask CreateCombineButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCombineButton_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCombineButton_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshButton()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = Button?.GetRootItem();
		if (val != null && ((UnrealObject)val).IsValid() && RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			Nullable itemLinkLguiPos = GetItemLinkLguiPos(Cluster.MainUid);
			if (!itemLinkLguiPos.HasValue)
			{
				Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, "[CombineEnsureLine] RefreshButton: mainLgui null", new ReadOnlySpan<(string, object)>(("mainUid", (object)Cluster.MainUid)));
				val.SetUIActive(false);
			}
			else
			{
				SetChildLocalByLgui(val, itemLinkLguiPos.Value);
				Button?.Refresh(Cluster.Row);
				val.SetUIActive(true);
			}
		}
	}

	private void RefreshLines()
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return;
		}
		(int, int)[] array = Cluster.Edges ?? Array.Empty<(int, int)>();
		EnsurePoolSize(array.Length);
		foreach (UUIItem item in LinePool)
		{
			item.SetUIActive(false);
		}
		for (int i = 0; i < array.Length && i < LinePool.Count; i++)
		{
			UUIItem val = LinePool[i];
			if (((UnrealObject)val).IsValid())
			{
				Nullable itemLinkLguiPos = GetItemLinkLguiPos(array[i].Item1);
				Nullable itemLinkLguiPos2 = GetItemLinkLguiPos(array[i].Item2);
				if (!itemLinkLguiPos.HasValue || !itemLinkLguiPos2.HasValue)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("fromUid", array[i].Item1);
					buffer[1] = ("toUid", array[i].Item2);
					buffer[2] = ("fromNull", !itemLinkLguiPos.HasValue);
					buffer[3] = ("toNull", !itemLinkLguiPos2.HasValue);
					instance.Warn((ELogModule)348, (ELogAuthor)107, "[CombineEnsureLine] RefreshLines: endpoint null", (ReadOnlySpan<(string, object)>)buffer);
					val.SetUIActive(false);
				}
				else
				{
					ApplyLineTransform(val, itemLinkLguiPos.Value, itemLinkLguiPos2.Value);
					val.SetUIActive(true);
				}
			}
		}
	}

	private void ApplyLineTransform(UUIItem line, FVector2D from, FVector2D to)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SetChildLocalByLgui(line, from);
		line.SetWidth(CalcDistance(from, to));
		FRotator val = new FRotator(0f, DangoBrawlCombineUtil.CalcCombineLineAngleDeg(from, to), 0f);
		line.SetUIRelativeRotation(ref val);
	}

	private void EnsurePoolSize(int size)
	{
		UUIItem item = GetItem(2);
		if (item != null && RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			while (LinePool.Count < size)
			{
				UUIItem val = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)RootItem);
				val.SetUIActive(false);
				LinePool.Add(val);
			}
		}
	}
}
