using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGuestOperateUiAnimationType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGuestOperateUiAnimationType GetRootAsIGuestOperateUiAnimationType(ByteBuffer _bb)
	{
		return GetRootAsIGuestOperateUiAnimationType(_bb, default);
	}

	public static IGuestOperateUiAnimationType GetRootAsIGuestOperateUiAnimationType(ByteBuffer _bb, IGuestOperateUiAnimationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGuestOperateUiAnimationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGuestOperateUiAnimationType> CreateIGuestOperateUiAnimationType(FlatBufferBuilder builder, EGuestOperateUiAnimation Type = EGuestOperateUiAnimation.Play)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGuestOperateUiAnimationType(builder);
	}

	public static void StartIGuestOperateUiAnimationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGuestOperateUiAnimation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGuestOperateUiAnimationType> EndIGuestOperateUiAnimationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGuestOperateUiAnimationType>(builder.EndTable());
	}

	public IGuestOperateUiAnimationTypeT UnPack()
	{
		IGuestOperateUiAnimationTypeT guestOperateUiAnimationTypeT = new IGuestOperateUiAnimationTypeT();
		UnPackTo(guestOperateUiAnimationTypeT);
		return guestOperateUiAnimationTypeT;
	}

	public void UnPackTo(IGuestOperateUiAnimationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGuestOperateUiAnimationType> Pack(FlatBufferBuilder builder, IGuestOperateUiAnimationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGuestOperateUiAnimationType(builder, _o.Type);
	}
}
