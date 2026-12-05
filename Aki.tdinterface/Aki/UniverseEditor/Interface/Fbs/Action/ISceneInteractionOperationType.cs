using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneInteractionOperationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneInteractionOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneInteractionOperationType.Enable;
			}
			return (ESceneInteractionOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneInteractionOperationType GetRootAsISceneInteractionOperationType(ByteBuffer _bb)
	{
		return GetRootAsISceneInteractionOperationType(_bb, default);
	}

	public static ISceneInteractionOperationType GetRootAsISceneInteractionOperationType(ByteBuffer _bb, ISceneInteractionOperationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneInteractionOperationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneInteractionOperationType> CreateISceneInteractionOperationType(FlatBufferBuilder builder, ESceneInteractionOperationType Type = ESceneInteractionOperationType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISceneInteractionOperationType(builder);
	}

	public static void StartISceneInteractionOperationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneInteractionOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISceneInteractionOperationType> EndISceneInteractionOperationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneInteractionOperationType>(builder.EndTable());
	}

	public ISceneInteractionOperationTypeT UnPack()
	{
		ISceneInteractionOperationTypeT sceneInteractionOperationTypeT = new ISceneInteractionOperationTypeT();
		UnPackTo(sceneInteractionOperationTypeT);
		return sceneInteractionOperationTypeT;
	}

	public void UnPackTo(ISceneInteractionOperationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISceneInteractionOperationType> Pack(FlatBufferBuilder builder, ISceneInteractionOperationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneInteractionOperationType(builder, _o.Type);
	}
}
