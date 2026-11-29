using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayGuestUiAnimation : IFlatbufferObject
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

	public IPlayGuestCartethyia? PlayGuestUiAnimation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayGuestCartethyia).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayGuestUiAnimation GetRootAsIPlayGuestUiAnimation(ByteBuffer _bb)
	{
		return GetRootAsIPlayGuestUiAnimation(_bb, default);
	}

	public static IPlayGuestUiAnimation GetRootAsIPlayGuestUiAnimation(ByteBuffer _bb, IPlayGuestUiAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayGuestUiAnimation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayGuestUiAnimation> CreateIPlayGuestUiAnimation(FlatBufferBuilder builder, EGuestOperateUiAnimation Type = EGuestOperateUiAnimation.Play, Offset<IPlayGuestCartethyia> PlayGuestUiAnimationOffset = default(Offset<IPlayGuestCartethyia>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPlayGuestUiAnimation(builder, PlayGuestUiAnimationOffset);
		AddType(builder, Type);
		return EndIPlayGuestUiAnimation(builder);
	}

	public static void StartIPlayGuestUiAnimation(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGuestOperateUiAnimation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPlayGuestUiAnimation(FlatBufferBuilder builder, Offset<IPlayGuestCartethyia> playGuestUiAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, playGuestUiAnimationOffset.Value, 0);
	}

	public static Offset<IPlayGuestUiAnimation> EndIPlayGuestUiAnimation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayGuestUiAnimation>(builder.EndTable());
	}

	public IPlayGuestUiAnimationT UnPack()
	{
		IPlayGuestUiAnimationT playGuestUiAnimationT = new IPlayGuestUiAnimationT();
		UnPackTo(playGuestUiAnimationT);
		return playGuestUiAnimationT;
	}

	public void UnPackTo(IPlayGuestUiAnimationT _o)
	{
		_o.Type = Type;
		_o.PlayGuestUiAnimation = (PlayGuestUiAnimation.HasValue ? PlayGuestUiAnimation.Value.UnPack() : null);
	}

	public static Offset<IPlayGuestUiAnimation> Pack(FlatBufferBuilder builder, IPlayGuestUiAnimationT _o)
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
		Offset<IPlayGuestCartethyia> playGuestUiAnimationOffset = ((_o.PlayGuestUiAnimation == null) ? default(Offset<IPlayGuestCartethyia>) : IPlayGuestCartethyia.Pack(builder, _o.PlayGuestUiAnimation));
		return CreateIPlayGuestUiAnimation(builder, _o.Type, playGuestUiAnimationOffset);
	}
}
