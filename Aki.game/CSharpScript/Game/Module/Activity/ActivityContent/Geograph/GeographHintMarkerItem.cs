using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographHintMarkerItem : GeographGuessPointItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographHintMarkerItem _003C_003E4__this;

		public int stage;

		public UUIItem parent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographHintMarkerItem geographHintMarkerItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					geographHintMarkerItem.Stage = stage;
					UniTask val = geographHintMarkerItem.CreateThenShowByResourceIdAsync("UiItem_PhotoActivityMapPoint", parent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__11>(ref val2, ref this);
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
				if (!geographHintMarkerItem.IsDestroyOrDestroying)
				{
					UUIItem? rootItem = geographHintMarkerItem.RootItem;
					if (rootItem != null && ((UnrealObject)rootItem).IsValid())
					{
						geographHintMarkerItem.ShowAs(EGeographPointMarkType.Clue);
						geographHintMarkerItem.SetNumText(geographHintMarkerItem.Stage);
						geographHintMarkerItem.SetAnswerLine(null);
						geographHintMarkerItem.SetCluePicVisible(visible: false, immediate: true);
					}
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

	private bool IsHintVisible = true;

	private bool IsCluePicRequested;

	private int HintTextureVersion;

	public int Stage { get; private set; }

	public FVector2D MapPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__11))]
	public UniTask InitAsync(UUIItem parent, int stage)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj.stage = stage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetHintVisible(bool visible, bool immediate = false)
	{
		if (!IsDestroyOrDestroying)
		{
			IsHintVisible = visible;
			if (visible && !GetActive())
			{
				SetUiActive(visibility: true);
			}
			SetClueMarkVisible(visible);
			SetNumTextVisible(visible);
			SetOutOfScreenArrowVisible(visible);
			base.SetCluePicVisible(visible && IsCluePicRequested, immediate);
		}
	}

	public override void SetCluePicVisible(bool visible, bool immediate = false)
	{
		IsCluePicRequested = visible;
		base.SetCluePicVisible(IsHintVisible & visible, immediate);
	}

	protected override void OnCluePicVisibilitySettled(bool visible)
	{
		if (!visible && !IsHintVisible)
		{
			SetUiActive(visibility: false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		HintTextureVersion++;
		base.OnBeforeDestroy();
	}

	public void SetHint(int levelId, FVector2D mapPosition)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MapPosition = mapPosition;
		int version = ++HintTextureVersion;
		float scale = ActivityGeographConfig.Instance.GetHintBubbleScale(levelId, Stage);
		UUITexture texture = GetCluePicTexture();
		if (texture == null)
		{
			return;
		}
		(GeographVector2DInt Min, GeographVector2DInt Max)? rect = ActivityGeographConfig.Instance.GetHintPhotoRect(levelId, Stage);
		TrySetTextureByPath(ActivityGeographConfig.Instance.GetTargetPhotoPath(levelId), texture, null, (bool success) =>
		{
			if (success && version == HintTextureVersion && !IsDestroyOrDestroying && ((UnrealObject)texture).IsValid())
			{
				GeographUiUtil.ShowTextureSubRect(texture, rect);
				UTexture texture2 = ((UUITextureBase)texture).GetTexture();
				UTexture2D val = (UTexture2D)(object)((texture2 is UTexture2D) ? texture2 : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					float num = ((!rect.HasValue) ? 1f : ((float)(rect.Value.Max.X - rect.Value.Min.X) / 10000f));
					float num2 = ((!rect.HasValue) ? 1f : ((float)(rect.Value.Max.Y - rect.Value.Min.Y) / 10000f));
					SetCluePicSize((float)val.Blueprint_GetSizeX() * num * scale, (float)val.Blueprint_GetSizeY() * num2 * scale);
				}
			}
		});
	}
}
