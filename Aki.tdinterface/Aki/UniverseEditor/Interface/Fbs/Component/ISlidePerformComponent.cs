using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISlidePerformComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SlideSpeed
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

	public int UpSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DownSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RailSplineEntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExchangeRailConfigsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ISlopeSlidePerform? SlidePerformConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ISlopeSlidePerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlidePerformComponent GetRootAsISlidePerformComponent(ByteBuffer _bb)
	{
		return GetRootAsISlidePerformComponent(_bb, default);
	}

	public static ISlidePerformComponent GetRootAsISlidePerformComponent(ByteBuffer _bb, ISlidePerformComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlidePerformComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IExchangeSlideRailConfig? ExchangeRailConfigs(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IExchangeSlideRailConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISlidePerformComponent> CreateISlidePerformComponent(FlatBufferBuilder builder, bool Disabled = false, int SlideSpeed = 0, int UpSpeed = 0, int DownSpeed = 0, int RailSplineEntityId = 0, VectorOffset ExchangeRailConfigsOffset = default(VectorOffset), Offset<ISlopeSlidePerform> SlidePerformConfigOffset = default(Offset<ISlopeSlidePerform>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddSlidePerformConfig(builder, SlidePerformConfigOffset);
		AddExchangeRailConfigs(builder, ExchangeRailConfigsOffset);
		AddRailSplineEntityId(builder, RailSplineEntityId);
		AddDownSpeed(builder, DownSpeed);
		AddUpSpeed(builder, UpSpeed);
		AddSlideSpeed(builder, SlideSpeed);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISlidePerformComponent(builder);
	}

	public static void StartISlidePerformComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSlideSpeed(FlatBufferBuilder builder, int slideSpeed)
	{
		builder.AddInt(1, slideSpeed, 0);
	}

	public static void AddUpSpeed(FlatBufferBuilder builder, int upSpeed)
	{
		builder.AddInt(2, upSpeed, 0);
	}

	public static void AddDownSpeed(FlatBufferBuilder builder, int downSpeed)
	{
		builder.AddInt(3, downSpeed, 0);
	}

	public static void AddRailSplineEntityId(FlatBufferBuilder builder, int railSplineEntityId)
	{
		builder.AddInt(4, railSplineEntityId, 0);
	}

	public static void AddExchangeRailConfigs(FlatBufferBuilder builder, VectorOffset exchangeRailConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, exchangeRailConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateExchangeRailConfigsVector(FlatBufferBuilder builder, Offset<IExchangeSlideRailConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExchangeRailConfigsVectorBlock(FlatBufferBuilder builder, Offset<IExchangeSlideRailConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IExchangeSlideRailConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExchangeRailConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IExchangeSlideRailConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IExchangeSlideRailConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExchangeRailConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IExchangeSlideRailConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExchangeRailConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSlidePerformConfig(FlatBufferBuilder builder, Offset<ISlopeSlidePerform> slidePerformConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, slidePerformConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ISlidePerformComponent> EndISlidePerformComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlidePerformComponent>(builder.EndTable());
	}

	public ISlidePerformComponentT UnPack()
	{
		ISlidePerformComponentT slidePerformComponentT = new ISlidePerformComponentT();
		UnPackTo(slidePerformComponentT);
		return slidePerformComponentT;
	}

	public void UnPackTo(ISlidePerformComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SlideSpeed = SlideSpeed;
		_o.UpSpeed = UpSpeed;
		_o.DownSpeed = DownSpeed;
		_o.RailSplineEntityId = RailSplineEntityId;
		_o.ExchangeRailConfigs = new List<IExchangeSlideRailConfigT>();
		for (int i = 0; i < ExchangeRailConfigsLength; i++)
		{
			_o.ExchangeRailConfigs.Add(ExchangeRailConfigs(i).HasValue ? ExchangeRailConfigs(i).Value.UnPack() : null);
		}
		_o.SlidePerformConfig = (SlidePerformConfig.HasValue ? SlidePerformConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISlidePerformComponent> Pack(FlatBufferBuilder builder, ISlidePerformComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset exchangeRailConfigsOffset = default;
		if (_o.ExchangeRailConfigs != null)
		{
			Offset<IExchangeSlideRailConfig>[] array = new Offset<IExchangeSlideRailConfig>[_o.ExchangeRailConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IExchangeSlideRailConfig.Pack(builder, _o.ExchangeRailConfigs[i]);
			}
			exchangeRailConfigsOffset = CreateExchangeRailConfigsVector(builder, array);
		}
		Offset<ISlopeSlidePerform> slidePerformConfigOffset = ((_o.SlidePerformConfig == null) ? default(Offset<ISlopeSlidePerform>) : ISlopeSlidePerform.Pack(builder, _o.SlidePerformConfig));
		return CreateISlidePerformComponent(builder, _o.Disabled, _o.SlideSpeed, _o.UpSpeed, _o.DownSpeed, _o.RailSplineEntityId, exchangeRailConfigsOffset, slidePerformConfigOffset, _o.NullMask);
	}
}
