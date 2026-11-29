using System;
using CSharpScript.Game.Common.Event;

public class UiModelDataComponent : UiModelComponentBase
{
	public int ModelConfigId;

	public EUiModelActorType? ModelActorType;

	public EUiModelUseWay? ModelUseWay;

	public EUiModelType? ModelType;

	private EUiModelLoadState ModelLoadStateInternal;

	private bool Visible;

	private bool? LoadingVisible;

	private float DitherEffectValue = 1f;

	private bool? PlanarReflectionRenderOffsetEnabled;

	private Nullable PlanarReflectionRenderOffset;

	private bool LoadingIconFollowActor;

	public EUiModelLoadState GetModelLoadState()
	{
		return ModelLoadStateInternal;
	}

	public void SetModelLoadState(EUiModelLoadState state)
	{
		ModelLoadStateInternal = state;
		switch (state)
		{
		case EUiModelLoadState.IsLoading:
			EventSystem.Instance.EmitWithTarget(Owner, EEventName.BeforeUiModelLoadStart);
			break;
		case EUiModelLoadState.LoadComplete:
			EventSystem.Instance.EmitWithTarget(Owner, EEventName.OnUiModelLoadComplete);
			break;
		}
	}

	public bool GetVisible()
	{
		return Visible;
	}

	public bool? GetLoadingVisible()
	{
		return LoadingVisible;
	}

	public void SetLoadingVisible(bool visible)
	{
		LoadingVisible = visible;
	}

	public void ClearLoadingVisible()
	{
		LoadingVisible = null;
	}

	public bool SetVisible(bool visible)
	{
		if (ModelLoadStateInternal == EUiModelLoadState.IsLoading)
		{
			LoadingVisible = visible;
			return true;
		}
		if (Visible == visible)
		{
			return false;
		}
		Visible = visible;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ModelUseWay", Owner.UseWay);
		buffer[1] = ("Visible", visible);
		instance.Info((ELogModule)71, (ELogAuthor)59, "设置Ui模型显隐", (ReadOnlySpan<(string, object)>)buffer);
		Owner.OnVisibleChange(visible);
		return true;
	}

	public float GetDitherEffectValue()
	{
		return DitherEffectValue;
	}

	public void SetDitherEffect(float value)
	{
		DitherEffectValue = value;
		Owner.OnSetDitherEffect(value);
	}

	public bool? GetPlanarReflectionRenderOffsetEnabled()
	{
		return PlanarReflectionRenderOffsetEnabled;
	}

	public Nullable GetPlanarReflectionRenderOffset()
	{
		return PlanarReflectionRenderOffset;
	}

	public void SetPlanarReflectionRenderOffset(bool enable, Nullable offset)
	{
		PlanarReflectionRenderOffsetEnabled = enable;
		PlanarReflectionRenderOffset = offset;
		Owner.OnPlanarReflectionRenderOffsetChange(enable, offset);
	}

	public bool GetLoadingIconFollowState()
	{
		return LoadingIconFollowActor;
	}

	public void SetLoadingIconFollowState(bool state)
	{
		LoadingIconFollowActor = state;
	}
}
