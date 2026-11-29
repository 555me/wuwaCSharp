using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientModifyEntityPrefabParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientExecEntityPrefabOption Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientExecEntityPrefabOption.ModifyPrefabParams;
			}
			return (EClientExecEntityPrefabOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string ReferenceActorKey
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TParamsPreset ParamsType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TParamsPreset.NONE;
			}
			return (TParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientModifyEntityPrefabParams GetRootAsIClientModifyEntityPrefabParams(ByteBuffer _bb)
	{
		return GetRootAsIClientModifyEntityPrefabParams(_bb, default);
	}

	public static IClientModifyEntityPrefabParams GetRootAsIClientModifyEntityPrefabParams(ByteBuffer _bb, IClientModifyEntityPrefabParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientModifyEntityPrefabParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetReferenceActorKeyBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetReferenceActorKeyArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTable? Params<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDecalParams ParamsAsIDecalParams()
	{
		return this.Params<IDecalParams>().Value;
	}

	public IEnergyFishParams ParamsAsIEnergyFishParams()
	{
		return this.Params<IEnergyFishParams>().Value;
	}

	public IFireBoxLampParams ParamsAsIFireBoxLampParams()
	{
		return this.Params<IFireBoxLampParams>().Value;
	}

	public IFishParams ParamsAsIFishParams()
	{
		return this.Params<IFishParams>().Value;
	}

	public ILightPlateParams ParamsAsILightPlateParams()
	{
		return this.Params<ILightPlateParams>().Value;
	}

	public IRushWarningEffectParams ParamsAsIRushWarningEffectParams()
	{
		return this.Params<IRushWarningEffectParams>().Value;
	}

	public IScoreDisplayMaterialParams ParamsAsIScoreDisplayMaterialParams()
	{
		return this.Params<IScoreDisplayMaterialParams>().Value;
	}

	public ITimeDisplayMaterialParams ParamsAsITimeDisplayMaterialParams()
	{
		return this.Params<ITimeDisplayMaterialParams>().Value;
	}

	public IWoodenBoxProliferateParams ParamsAsIWoodenBoxProliferateParams()
	{
		return this.Params<IWoodenBoxProliferateParams>().Value;
	}

	public static Offset<IClientModifyEntityPrefabParams> CreateIClientModifyEntityPrefabParams(FlatBufferBuilder builder, EClientExecEntityPrefabOption Type = EClientExecEntityPrefabOption.ModifyPrefabParams, int EntityId = 0, StringOffset ReferenceActorKeyOffset = default(StringOffset), TParamsPreset Params_type = TParamsPreset.NONE, int ParamsOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddParams(builder, ParamsOffset);
		AddReferenceActorKey(builder, ReferenceActorKeyOffset);
		AddEntityId(builder, EntityId);
		AddParamsType(builder, Params_type);
		AddType(builder, Type);
		return EndIClientModifyEntityPrefabParams(builder);
	}

	public static void StartIClientModifyEntityPrefabParams(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EClientExecEntityPrefabOption type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddReferenceActorKey(FlatBufferBuilder builder, StringOffset referenceActorKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, referenceActorKeyOffset.Value, 0);
	}

	public static void AddParamsType(FlatBufferBuilder builder, TParamsPreset paramsType)
	{
		builder.AddByte(3, (byte)paramsType, (byte)0);
	}

	public static void AddParams(FlatBufferBuilder builder, int paramsOffset)
	{
		builder.AddOffset(4, paramsOffset, 0);
	}

	public static Offset<IClientModifyEntityPrefabParams> EndIClientModifyEntityPrefabParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientModifyEntityPrefabParams>(builder.EndTable());
	}

	public IClientModifyEntityPrefabParamsT UnPack()
	{
		IClientModifyEntityPrefabParamsT clientModifyEntityPrefabParamsT = new IClientModifyEntityPrefabParamsT();
		UnPackTo(clientModifyEntityPrefabParamsT);
		return clientModifyEntityPrefabParamsT;
	}

	public void UnPackTo(IClientModifyEntityPrefabParamsT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.ReferenceActorKey = ReferenceActorKey;
		_o.Params = new TParamsPresetUnion();
		_o.Params.Type = ParamsType;
		switch (ParamsType)
		{
		case TParamsPreset.IDecalParams:
			_o.Params.Value = (this.Params<IDecalParams>().HasValue ? this.Params<IDecalParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.IEnergyFishParams:
			_o.Params.Value = (this.Params<IEnergyFishParams>().HasValue ? this.Params<IEnergyFishParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.IFireBoxLampParams:
			_o.Params.Value = (this.Params<IFireBoxLampParams>().HasValue ? this.Params<IFireBoxLampParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.IFishParams:
			_o.Params.Value = (this.Params<IFishParams>().HasValue ? this.Params<IFishParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.ILightPlateParams:
			_o.Params.Value = (this.Params<ILightPlateParams>().HasValue ? this.Params<ILightPlateParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.IRushWarningEffectParams:
			_o.Params.Value = (this.Params<IRushWarningEffectParams>().HasValue ? this.Params<IRushWarningEffectParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.IScoreDisplayMaterialParams:
			_o.Params.Value = (this.Params<IScoreDisplayMaterialParams>().HasValue ? this.Params<IScoreDisplayMaterialParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.ITimeDisplayMaterialParams:
			_o.Params.Value = (this.Params<ITimeDisplayMaterialParams>().HasValue ? this.Params<ITimeDisplayMaterialParams>().Value.UnPack() : null);
			break;
		case TParamsPreset.IWoodenBoxProliferateParams:
			_o.Params.Value = (this.Params<IWoodenBoxProliferateParams>().HasValue ? this.Params<IWoodenBoxProliferateParams>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IClientModifyEntityPrefabParams> Pack(FlatBufferBuilder builder, IClientModifyEntityPrefabParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset referenceActorKeyOffset = ((_o.ReferenceActorKey == null) ? default(StringOffset) : builder.CreateString(_o.ReferenceActorKey));
		TParamsPreset params_type = ((_o.Params != null) ? _o.Params.Type : TParamsPreset.NONE);
		int paramsOffset = ((_o.Params != null) ? TParamsPresetUnion.Pack(builder, _o.Params) : 0);
		return CreateIClientModifyEntityPrefabParams(builder, _o.Type, _o.EntityId, referenceActorKeyOffset, params_type, paramsOffset);
	}
}
