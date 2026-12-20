using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public sealed class GeographMapAimItem : UiPanelBase
{
	private enum EComponent
	{
		Ruler01,
		Ruler02,
		SprDesc01Point
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBindAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem aimRoot;

		public GeographMapAimItem _003C_003E4__this;

		private bool _003CwasActive_003E5__2;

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
			GeographMapAimItem geographMapAimItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CwasActive_003E5__2 = aimRoot.IsUIActiveSelf();
					UniTask val = geographMapAimItem.CreateThenShowByActorAsync(((UActorComponent)aimRoot).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBindAsync_003Ed__9>(ref val2, ref this);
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
				if (!geographMapAimItem.IsDestroyOrDestroying && ((UnrealObject)aimRoot).IsValid())
				{
					aimRoot.SetUIActive(_003CwasActive_003E5__2);
					geographMapAimItem.InitSequenceNodes(aimRoot);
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

	private readonly FName NameSliderX = FNameUtil.GetDynamicFName("SliderX").Value;

	private UUIBatchGeometryRenderable? HorizonScaleXTexture;

	private UUIBatchGeometryRenderable? HorizonScaleYTexture;

	private LevelSequencePlayer? AimSequencePlayer;

	private LevelSequencePlayer? RecordingRedDotPlayer;

	private bool IsAimChecked;

	public GeographMapAimItem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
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

	[AsyncStateMachine(typeof(_003CBindAsync_003Ed__9))]
	public UniTask BindAsync(UUIItem aimRoot)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBindAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.aimRoot = aimRoot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBindAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		AimSequencePlayer?.Clear();
		AimSequencePlayer = null;
		RecordingRedDotPlayer?.Clear();
		RecordingRedDotPlayer = null;
		HorizonScaleXTexture = null;
		HorizonScaleYTexture = null;
	}

	public void RefreshRuler((int X, int Y) aimedWorld, (GeographVector2DInt Min, GeographVector2DInt Max) moveBox)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		GeographVector2DInt item = moveBox.Min;
		GeographVector2DInt item2 = moveBox.Max;
		int num = item2.X - item.X;
		int num2 = item2.Y - item.Y;
		float num3 = 10f;
		if (HorizonScaleXTexture != null && num != 0 && num3 > 0f)
		{
			float num4 = Fraction((double)(aimedWorld.X - item.X) * (double)num3 / (double)num);
			HorizonScaleXTexture.SetCustomMaterialScalarParameter(NameSliderX, num4);
		}
		if (HorizonScaleYTexture != null && num2 != 0 && num3 > 0f)
		{
			float num5 = Fraction((double)(aimedWorld.Y - item.Y) * (double)num3 / (double)num2);
			HorizonScaleYTexture.SetCustomMaterialScalarParameter(NameSliderX, num5);
		}
	}

	public void SetAimChecked(bool isChecked)
	{
		if (isChecked != IsAimChecked)
		{
			IsAimChecked = isChecked;
			string sequenceName = (isChecked ? "Checked" : "Unchecked");
			AimSequencePlayer?.PlaySequencePurely(sequenceName);
		}
	}

	public void PlayRecordingRedDotBlink()
	{
		RecordingRedDotPlayer?.PlaySequencePurely("AutoLoop");
	}

	private void InitSequenceNodes(UUIItem aimRoot)
	{
		UUIBatchGeometryRenderable renderable = GetRenderable(EComponent.Ruler01);
		UUIBatchGeometryRenderable renderable2 = GetRenderable(EComponent.Ruler02);
		if (HasMaterial(renderable, "MI_HorizonScaleY"))
		{
			HorizonScaleXTexture = renderable2;
			HorizonScaleYTexture = renderable;
		}
		else
		{
			HorizonScaleXTexture = renderable;
			HorizonScaleYTexture = renderable2;
		}
		if (GeographUiNodeUtil.HasSequence(aimRoot, "Checked"))
		{
			AimSequencePlayer = new LevelSequencePlayer(aimRoot);
		}
		UUIItem item = GetItem(2);
		if (item != null && GeographUiNodeUtil.HasSequence(item, "AutoLoop"))
		{
			RecordingRedDotPlayer = new LevelSequencePlayer(item);
		}
		if (HorizonScaleXTexture == null || HorizonScaleYTexture == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("HasX", HorizonScaleXTexture != null);
			buffer[1] = ("HasY", HorizonScaleYTexture != null);
			instance.Warn((ELogModule)202, (ELogAuthor)124, "[GeographMapAimItem] 未找到地图刻度材质节点", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (AimSequencePlayer == null)
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)124, "[GeographMapAimItem] 未找到瞄准框动效节点", default(ReadOnlySpan<(string, object)>));
		}
		if (RecordingRedDotPlayer == null)
		{
			Log.Instance.Warn((ELogModule)202, (ELogAuthor)124, "[GeographMapAimItem] 未找到小红点闪动节点", default(ReadOnlySpan<(string, object)>));
		}
	}

	private UUIBatchGeometryRenderable? GetRenderable(EComponent component)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem((int)component);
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

	private static float Fraction(double value)
	{
		return (float)(value - Math.Floor(value));
	}
}
