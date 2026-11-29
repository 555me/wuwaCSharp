using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGuestOperateUiAnimation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TGuestOperateUiAnimation UiAnimationConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TGuestOperateUiAnimation.NONE;
			}
			return (TGuestOperateUiAnimation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGuestOperateUiAnimation GetRootAsIGuestOperateUiAnimation(ByteBuffer _bb)
	{
		return GetRootAsIGuestOperateUiAnimation(_bb, default);
	}

	public static IGuestOperateUiAnimation GetRootAsIGuestOperateUiAnimation(ByteBuffer _bb, IGuestOperateUiAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGuestOperateUiAnimation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UiAnimationConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayGuestUiAnimation UiAnimationConfigAsIPlayGuestUiAnimation()
	{
		return this.UiAnimationConfig<IPlayGuestUiAnimation>().Value;
	}

	public IStopGuestUiAnimation UiAnimationConfigAsIStopGuestUiAnimation()
	{
		return this.UiAnimationConfig<IStopGuestUiAnimation>().Value;
	}

	public static Offset<IGuestOperateUiAnimation> CreateIGuestOperateUiAnimation(FlatBufferBuilder builder, TGuestOperateUiAnimation UiAnimationConfig_type = TGuestOperateUiAnimation.NONE, int UiAnimationConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddUiAnimationConfig(builder, UiAnimationConfigOffset);
		AddUiAnimationConfigType(builder, UiAnimationConfig_type);
		return EndIGuestOperateUiAnimation(builder);
	}

	public static void StartIGuestOperateUiAnimation(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddUiAnimationConfigType(FlatBufferBuilder builder, TGuestOperateUiAnimation uiAnimationConfigType)
	{
		builder.AddByte(0, (byte)uiAnimationConfigType, (byte)0);
	}

	public static void AddUiAnimationConfig(FlatBufferBuilder builder, int uiAnimationConfigOffset)
	{
		builder.AddOffset(1, uiAnimationConfigOffset, 0);
	}

	public static Offset<IGuestOperateUiAnimation> EndIGuestOperateUiAnimation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGuestOperateUiAnimation>(builder.EndTable());
	}

	public IGuestOperateUiAnimationT UnPack()
	{
		IGuestOperateUiAnimationT guestOperateUiAnimationT = new IGuestOperateUiAnimationT();
		UnPackTo(guestOperateUiAnimationT);
		return guestOperateUiAnimationT;
	}

	public void UnPackTo(IGuestOperateUiAnimationT _o)
	{
		_o.UiAnimationConfig = new TGuestOperateUiAnimationUnion();
		_o.UiAnimationConfig.Type = UiAnimationConfigType;
		switch (UiAnimationConfigType)
		{
		case TGuestOperateUiAnimation.IPlayGuestUiAnimation:
			_o.UiAnimationConfig.Value = (this.UiAnimationConfig<IPlayGuestUiAnimation>().HasValue ? this.UiAnimationConfig<IPlayGuestUiAnimation>().Value.UnPack() : null);
			break;
		case TGuestOperateUiAnimation.IStopGuestUiAnimation:
			_o.UiAnimationConfig.Value = (this.UiAnimationConfig<IStopGuestUiAnimation>().HasValue ? this.UiAnimationConfig<IStopGuestUiAnimation>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IGuestOperateUiAnimation> Pack(FlatBufferBuilder builder, IGuestOperateUiAnimationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TGuestOperateUiAnimation uiAnimationConfig_type = ((_o.UiAnimationConfig != null) ? _o.UiAnimationConfig.Type : TGuestOperateUiAnimation.NONE);
		int uiAnimationConfigOffset = ((_o.UiAnimationConfig != null) ? TGuestOperateUiAnimationUnion.Pack(builder, _o.UiAnimationConfig) : 0);
		return CreateIGuestOperateUiAnimation(builder, uiAnimationConfig_type, uiAnimationConfigOffset);
	}
}
