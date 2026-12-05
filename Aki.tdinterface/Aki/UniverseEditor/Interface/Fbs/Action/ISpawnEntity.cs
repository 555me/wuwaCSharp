using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpawnEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityDataId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ITransform? Transform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TVarRef SaveType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawnEntity GetRootAsISpawnEntity(ByteBuffer _bb)
	{
		return GetRootAsISpawnEntity(_bb, default);
	}

	public static ISpawnEntity GetRootAsISpawnEntity(ByteBuffer _bb, ISpawnEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Save<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef SaveAsIConstVarRef()
	{
		return this.Save<IConstVarRef>().Value;
	}

	public IGlobalVarRef SaveAsIGlobalVarRef()
	{
		return this.Save<IGlobalVarRef>().Value;
	}

	public IOtherVarRef SaveAsIOtherVarRef()
	{
		return this.Save<IOtherVarRef>().Value;
	}

	public ISelfVarRef SaveAsISelfVarRef()
	{
		return this.Save<ISelfVarRef>().Value;
	}

	public ISystemVarRef SaveAsISystemVarRef()
	{
		return this.Save<ISystemVarRef>().Value;
	}

	public static Offset<ISpawnEntity> CreateISpawnEntity(FlatBufferBuilder builder, int EntityDataId = 0, Offset<ITransform> TransformOffset = default(Offset<ITransform>), TVarRef Save_type = TVarRef.NONE, int SaveOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSave(builder, SaveOffset);
		AddTransform(builder, TransformOffset);
		AddEntityDataId(builder, EntityDataId);
		AddSaveType(builder, Save_type);
		return EndISpawnEntity(builder);
	}

	public static void StartISpawnEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEntityDataId(FlatBufferBuilder builder, int entityDataId)
	{
		builder.AddInt(0, entityDataId, 0);
	}

	public static void AddTransform(FlatBufferBuilder builder, Offset<ITransform> transformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, transformOffset.Value, 0);
	}

	public static void AddSaveType(FlatBufferBuilder builder, TVarRef saveType)
	{
		builder.AddByte(2, (byte)saveType, (byte)0);
	}

	public static void AddSave(FlatBufferBuilder builder, int saveOffset)
	{
		builder.AddOffset(3, saveOffset, 0);
	}

	public static Offset<ISpawnEntity> EndISpawnEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnEntity>(builder.EndTable());
	}

	public ISpawnEntityT UnPack()
	{
		ISpawnEntityT spawnEntityT = new ISpawnEntityT();
		UnPackTo(spawnEntityT);
		return spawnEntityT;
	}

	public void UnPackTo(ISpawnEntityT _o)
	{
		_o.EntityDataId = EntityDataId;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
		_o.Save = new TVarRefUnion();
		_o.Save.Type = SaveType;
		switch (SaveType)
		{
		case TVarRef.IConstVarRef:
			_o.Save.Value = (this.Save<IConstVarRef>().HasValue ? this.Save<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Save.Value = (this.Save<IGlobalVarRef>().HasValue ? this.Save<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Save.Value = (this.Save<IOtherVarRef>().HasValue ? this.Save<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Save.Value = (this.Save<ISelfVarRef>().HasValue ? this.Save<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Save.Value = (this.Save<ISystemVarRef>().HasValue ? this.Save<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISpawnEntity> Pack(FlatBufferBuilder builder, ISpawnEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITransform> transformOffset = ((_o.Transform == null) ? default(Offset<ITransform>) : ITransform.Pack(builder, _o.Transform));
		TVarRef save_type = ((_o.Save != null) ? _o.Save.Type : TVarRef.NONE);
		int saveOffset = ((_o.Save != null) ? TVarRefUnion.Pack(builder, _o.Save) : 0);
		return CreateISpawnEntity(builder, _o.EntityDataId, transformOffset, save_type, saveOffset);
	}
}
