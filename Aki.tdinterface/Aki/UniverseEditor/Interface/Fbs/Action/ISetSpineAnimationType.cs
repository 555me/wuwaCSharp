using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSpineAnimationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetSpineAnimation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetSpineAnimation.Play;
			}
			return (ESetSpineAnimation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetSpineAnimationType GetRootAsISetSpineAnimationType(ByteBuffer _bb)
	{
		return GetRootAsISetSpineAnimationType(_bb, default);
	}

	public static ISetSpineAnimationType GetRootAsISetSpineAnimationType(ByteBuffer _bb, ISetSpineAnimationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSpineAnimationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetSpineAnimationType> CreateISetSpineAnimationType(FlatBufferBuilder builder, ESetSpineAnimation Type = ESetSpineAnimation.Play)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISetSpineAnimationType(builder);
	}

	public static void StartISetSpineAnimationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESetSpineAnimation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISetSpineAnimationType> EndISetSpineAnimationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetSpineAnimationType>(builder.EndTable());
	}

	public ISetSpineAnimationTypeT UnPack()
	{
		ISetSpineAnimationTypeT setSpineAnimationTypeT = new ISetSpineAnimationTypeT();
		UnPackTo(setSpineAnimationTypeT);
		return setSpineAnimationTypeT;
	}

	public void UnPackTo(ISetSpineAnimationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISetSpineAnimationType> Pack(FlatBufferBuilder builder, ISetSpineAnimationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetSpineAnimationType(builder, _o.Type);
	}
}
