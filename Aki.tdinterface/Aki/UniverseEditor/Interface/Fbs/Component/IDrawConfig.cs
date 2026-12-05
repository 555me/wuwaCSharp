using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDrawConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DrawDelay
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

	public int DrawTime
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

	public int DrawAlignTime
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

	public int DrawAlignHeight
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

	public string DrawCameraShake
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDrawConfig GetRootAsIDrawConfig(ByteBuffer _bb)
	{
		return GetRootAsIDrawConfig(_bb, default);
	}

	public static IDrawConfig GetRootAsIDrawConfig(ByteBuffer _bb, IDrawConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDrawConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDrawCameraShakeBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDrawCameraShakeArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IDrawConfig> CreateIDrawConfig(FlatBufferBuilder builder, int DrawDelay = 0, int DrawTime = 0, int DrawAlignTime = 0, int DrawAlignHeight = 0, StringOffset DrawCameraShakeOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDrawCameraShake(builder, DrawCameraShakeOffset);
		AddDrawAlignHeight(builder, DrawAlignHeight);
		AddDrawAlignTime(builder, DrawAlignTime);
		AddDrawTime(builder, DrawTime);
		AddDrawDelay(builder, DrawDelay);
		return EndIDrawConfig(builder);
	}

	public static void StartIDrawConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDrawDelay(FlatBufferBuilder builder, int drawDelay)
	{
		builder.AddInt(0, drawDelay, 0);
	}

	public static void AddDrawTime(FlatBufferBuilder builder, int drawTime)
	{
		builder.AddInt(1, drawTime, 0);
	}

	public static void AddDrawAlignTime(FlatBufferBuilder builder, int drawAlignTime)
	{
		builder.AddInt(2, drawAlignTime, 0);
	}

	public static void AddDrawAlignHeight(FlatBufferBuilder builder, int drawAlignHeight)
	{
		builder.AddInt(3, drawAlignHeight, 0);
	}

	public static void AddDrawCameraShake(FlatBufferBuilder builder, StringOffset drawCameraShakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, drawCameraShakeOffset.Value, 0);
	}

	public static Offset<IDrawConfig> EndIDrawConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDrawConfig>(builder.EndTable());
	}

	public IDrawConfigT UnPack()
	{
		IDrawConfigT drawConfigT = new IDrawConfigT();
		UnPackTo(drawConfigT);
		return drawConfigT;
	}

	public void UnPackTo(IDrawConfigT _o)
	{
		_o.DrawDelay = DrawDelay;
		_o.DrawTime = DrawTime;
		_o.DrawAlignTime = DrawAlignTime;
		_o.DrawAlignHeight = DrawAlignHeight;
		_o.DrawCameraShake = DrawCameraShake;
	}

	public static Offset<IDrawConfig> Pack(FlatBufferBuilder builder, IDrawConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset drawCameraShakeOffset = ((_o.DrawCameraShake == null) ? default(StringOffset) : builder.CreateString(_o.DrawCameraShake));
		return CreateIDrawConfig(builder, _o.DrawDelay, _o.DrawTime, _o.DrawAlignTime, _o.DrawAlignHeight, drawCameraShakeOffset);
	}
}
