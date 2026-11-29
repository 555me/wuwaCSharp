using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILetGoDestroyCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleControlDestroyCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleControlDestroyCondition.LetGo;
			}
			return (ETeleControlDestroyCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILetGoDestroyCondition GetRootAsILetGoDestroyCondition(ByteBuffer _bb)
	{
		return GetRootAsILetGoDestroyCondition(_bb, default);
	}

	public static ILetGoDestroyCondition GetRootAsILetGoDestroyCondition(ByteBuffer _bb, ILetGoDestroyCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILetGoDestroyCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILetGoDestroyCondition> CreateILetGoDestroyCondition(FlatBufferBuilder builder, ETeleControlDestroyCondition Type = ETeleControlDestroyCondition.LetGo)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILetGoDestroyCondition(builder);
	}

	public static void StartILetGoDestroyCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleControlDestroyCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILetGoDestroyCondition> EndILetGoDestroyCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILetGoDestroyCondition>(builder.EndTable());
	}

	public ILetGoDestroyConditionT UnPack()
	{
		ILetGoDestroyConditionT letGoDestroyConditionT = new ILetGoDestroyConditionT();
		UnPackTo(letGoDestroyConditionT);
		return letGoDestroyConditionT;
	}

	public void UnPackTo(ILetGoDestroyConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILetGoDestroyCondition> Pack(FlatBufferBuilder builder, ILetGoDestroyConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILetGoDestroyCondition(builder, _o.Type);
	}
}
