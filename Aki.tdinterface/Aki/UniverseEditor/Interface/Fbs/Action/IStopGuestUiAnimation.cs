using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopGuestUiAnimation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGuestOperateUiAnimation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGuestOperateUiAnimation.Play;
			}
			return (EGuestOperateUiAnimation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IStopGuestCartethyia? StopGuestUiAnimation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IStopGuestCartethyia).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStopGuestUiAnimation GetRootAsIStopGuestUiAnimation(ByteBuffer _bb)
	{
		return GetRootAsIStopGuestUiAnimation(_bb, default);
	}

	public static IStopGuestUiAnimation GetRootAsIStopGuestUiAnimation(ByteBuffer _bb, IStopGuestUiAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopGuestUiAnimation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStopGuestUiAnimation> CreateIStopGuestUiAnimation(FlatBufferBuilder builder, EGuestOperateUiAnimation Type = EGuestOperateUiAnimation.Play, Offset<IStopGuestCartethyia> StopGuestUiAnimationOffset = default(Offset<IStopGuestCartethyia>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStopGuestUiAnimation(builder, StopGuestUiAnimationOffset);
		AddType(builder, Type);
		return EndIStopGuestUiAnimation(builder);
	}

	public static void StartIStopGuestUiAnimation(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGuestOperateUiAnimation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStopGuestUiAnimation(FlatBufferBuilder builder, Offset<IStopGuestCartethyia> stopGuestUiAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stopGuestUiAnimationOffset.Value, 0);
	}

	public static Offset<IStopGuestUiAnimation> EndIStopGuestUiAnimation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopGuestUiAnimation>(builder.EndTable());
	}

	public IStopGuestUiAnimationT UnPack()
	{
		IStopGuestUiAnimationT stopGuestUiAnimationT = new IStopGuestUiAnimationT();
		UnPackTo(stopGuestUiAnimationT);
		return stopGuestUiAnimationT;
	}

	public void UnPackTo(IStopGuestUiAnimationT _o)
	{
		_o.Type = Type;
		_o.StopGuestUiAnimation = (StopGuestUiAnimation.HasValue ? StopGuestUiAnimation.Value.UnPack() : null);
	}

	public static Offset<IStopGuestUiAnimation> Pack(FlatBufferBuilder builder, IStopGuestUiAnimationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IStopGuestCartethyia> stopGuestUiAnimationOffset = ((_o.StopGuestUiAnimation == null) ? default(Offset<IStopGuestCartethyia>) : IStopGuestCartethyia.Pack(builder, _o.StopGuestUiAnimation));
		return CreateIStopGuestUiAnimation(builder, _o.Type, stopGuestUiAnimationOffset);
	}
}
