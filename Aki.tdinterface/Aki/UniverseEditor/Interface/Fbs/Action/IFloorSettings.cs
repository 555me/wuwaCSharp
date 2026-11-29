using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFloorSettings : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string MeshPath
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MaterialPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVector2? Scale
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float ShowTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DisappearTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFloorSettings GetRootAsIFloorSettings(ByteBuffer _bb)
	{
		return GetRootAsIFloorSettings(_bb, default);
	}

	public static IFloorSettings GetRootAsIFloorSettings(ByteBuffer _bb, IFloorSettings obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFloorSettings __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMeshPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMeshPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetMaterialPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMaterialPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFloorSettings> CreateIFloorSettings(FlatBufferBuilder builder, StringOffset MeshPathOffset = default(StringOffset), StringOffset MaterialPathOffset = default(StringOffset), Offset<IVector2> ScaleOffset = default(Offset<IVector2>), float ShowTime = 0f, float DisappearTime = 0f)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDisappearTime(builder, DisappearTime);
		AddShowTime(builder, ShowTime);
		AddScale(builder, ScaleOffset);
		AddMaterialPath(builder, MaterialPathOffset);
		AddMeshPath(builder, MeshPathOffset);
		return EndIFloorSettings(builder);
	}

	public static void StartIFloorSettings(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMeshPath(FlatBufferBuilder builder, StringOffset meshPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, meshPathOffset.Value, 0);
	}

	public static void AddMaterialPath(FlatBufferBuilder builder, StringOffset materialPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, materialPathOffset.Value, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, Offset<IVector2> scaleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, scaleOffset.Value, 0);
	}

	public static void AddShowTime(FlatBufferBuilder builder, float showTime)
	{
		builder.AddFloat(3, showTime, 0.0);
	}

	public static void AddDisappearTime(FlatBufferBuilder builder, float disappearTime)
	{
		builder.AddFloat(4, disappearTime, 0.0);
	}

	public static Offset<IFloorSettings> EndIFloorSettings(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFloorSettings>(builder.EndTable());
	}

	public IFloorSettingsT UnPack()
	{
		IFloorSettingsT floorSettingsT = new IFloorSettingsT();
		UnPackTo(floorSettingsT);
		return floorSettingsT;
	}

	public void UnPackTo(IFloorSettingsT _o)
	{
		_o.MeshPath = MeshPath;
		_o.MaterialPath = MaterialPath;
		_o.Scale = (Scale.HasValue ? Scale.Value.UnPack() : null);
		_o.ShowTime = ShowTime;
		_o.DisappearTime = DisappearTime;
	}

	public static Offset<IFloorSettings> Pack(FlatBufferBuilder builder, IFloorSettingsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset meshPathOffset = ((_o.MeshPath == null) ? default(StringOffset) : builder.CreateString(_o.MeshPath));
		StringOffset materialPathOffset = ((_o.MaterialPath == null) ? default(StringOffset) : builder.CreateString(_o.MaterialPath));
		Offset<IVector2> scaleOffset = ((_o.Scale == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Scale));
		return CreateIFloorSettings(builder, meshPathOffset, materialPathOffset, scaleOffset, _o.ShowTime, _o.DisappearTime);
	}
}
