using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAIBehaviourBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelAIBehaviourType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelAIBehaviourType.Spline;
			}
			return (ELevelAIBehaviourType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelAIBehaviourBase GetRootAsILevelAIBehaviourBase(ByteBuffer _bb)
	{
		return GetRootAsILevelAIBehaviourBase(_bb, default);
	}

	public static ILevelAIBehaviourBase GetRootAsILevelAIBehaviourBase(ByteBuffer _bb, ILevelAIBehaviourBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAIBehaviourBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelAIBehaviourBase> CreateILevelAIBehaviourBase(FlatBufferBuilder builder, ELevelAIBehaviourType Type = ELevelAIBehaviourType.Spline)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILevelAIBehaviourBase(builder);
	}

	public static void StartILevelAIBehaviourBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelAIBehaviourType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILevelAIBehaviourBase> EndILevelAIBehaviourBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelAIBehaviourBase>(builder.EndTable());
	}

	public ILevelAIBehaviourBaseT UnPack()
	{
		ILevelAIBehaviourBaseT levelAIBehaviourBaseT = new ILevelAIBehaviourBaseT();
		UnPackTo(levelAIBehaviourBaseT);
		return levelAIBehaviourBaseT;
	}

	public void UnPackTo(ILevelAIBehaviourBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILevelAIBehaviourBase> Pack(FlatBufferBuilder builder, ILevelAIBehaviourBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevelAIBehaviourBase(builder, _o.Type);
	}
}
