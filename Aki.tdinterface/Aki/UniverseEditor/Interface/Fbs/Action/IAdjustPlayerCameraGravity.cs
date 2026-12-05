using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustPlayerCameraGravity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TGravityDirection GravityDirectionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TGravityDirection.NONE;
			}
			return (TGravityDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float LerpTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string LerpCurve
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IAdjustPlayerCameraGravity GetRootAsIAdjustPlayerCameraGravity(ByteBuffer _bb)
	{
		return GetRootAsIAdjustPlayerCameraGravity(_bb, default);
	}

	public static IAdjustPlayerCameraGravity GetRootAsIAdjustPlayerCameraGravity(ByteBuffer _bb, IAdjustPlayerCameraGravity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustPlayerCameraGravity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? GravityDirection<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGravityDirectionByEntityGravity GravityDirectionAsIGravityDirectionByEntityGravity()
	{
		return this.GravityDirection<IGravityDirectionByEntityGravity>().Value;
	}

	public IGravityDirectionSelfRotation GravityDirectionAsIGravityDirectionSelfRotation()
	{
		return this.GravityDirection<IGravityDirectionSelfRotation>().Value;
	}

	public IGravityDirectionVectorInfo GravityDirectionAsIGravityDirectionVectorInfo()
	{
		return this.GravityDirection<IGravityDirectionVectorInfo>().Value;
	}

	public IGravityDirectionWorldAxis GravityDirectionAsIGravityDirectionWorldAxis()
	{
		return this.GravityDirection<IGravityDirectionWorldAxis>().Value;
	}

	public Span<byte> GetLerpCurveBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetLerpCurveArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IAdjustPlayerCameraGravity> CreateIAdjustPlayerCameraGravity(FlatBufferBuilder builder, TGravityDirection GravityDirection_type = TGravityDirection.NONE, int GravityDirectionOffset = 0, float LerpTime = 0f, StringOffset LerpCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLerpCurve(builder, LerpCurveOffset);
		AddLerpTime(builder, LerpTime);
		AddGravityDirection(builder, GravityDirectionOffset);
		AddGravityDirectionType(builder, GravityDirection_type);
		return EndIAdjustPlayerCameraGravity(builder);
	}

	public static void StartIAdjustPlayerCameraGravity(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddGravityDirectionType(FlatBufferBuilder builder, TGravityDirection gravityDirectionType)
	{
		builder.AddByte(0, (byte)gravityDirectionType, (byte)0);
	}

	public static void AddGravityDirection(FlatBufferBuilder builder, int gravityDirectionOffset)
	{
		builder.AddOffset(1, gravityDirectionOffset, 0);
	}

	public static void AddLerpTime(FlatBufferBuilder builder, float lerpTime)
	{
		builder.AddFloat(2, lerpTime, 0.0);
	}

	public static void AddLerpCurve(FlatBufferBuilder builder, StringOffset lerpCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, lerpCurveOffset.Value, 0);
	}

	public static Offset<IAdjustPlayerCameraGravity> EndIAdjustPlayerCameraGravity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustPlayerCameraGravity>(builder.EndTable());
	}

	public IAdjustPlayerCameraGravityT UnPack()
	{
		IAdjustPlayerCameraGravityT adjustPlayerCameraGravityT = new IAdjustPlayerCameraGravityT();
		UnPackTo(adjustPlayerCameraGravityT);
		return adjustPlayerCameraGravityT;
	}

	public void UnPackTo(IAdjustPlayerCameraGravityT _o)
	{
		_o.GravityDirection = new TGravityDirectionUnion();
		_o.GravityDirection.Type = GravityDirectionType;
		switch (GravityDirectionType)
		{
		case TGravityDirection.IGravityDirectionByEntityGravity:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionByEntityGravity>().HasValue ? this.GravityDirection<IGravityDirectionByEntityGravity>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionSelfRotation:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionSelfRotation>().HasValue ? this.GravityDirection<IGravityDirectionSelfRotation>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionVectorInfo:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionVectorInfo>().HasValue ? this.GravityDirection<IGravityDirectionVectorInfo>().Value.UnPack() : null);
			break;
		case TGravityDirection.IGravityDirectionWorldAxis:
			_o.GravityDirection.Value = (this.GravityDirection<IGravityDirectionWorldAxis>().HasValue ? this.GravityDirection<IGravityDirectionWorldAxis>().Value.UnPack() : null);
			break;
		}
		_o.LerpTime = LerpTime;
		_o.LerpCurve = LerpCurve;
	}

	public static Offset<IAdjustPlayerCameraGravity> Pack(FlatBufferBuilder builder, IAdjustPlayerCameraGravityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TGravityDirection gravityDirection_type = ((_o.GravityDirection != null) ? _o.GravityDirection.Type : TGravityDirection.NONE);
		int gravityDirectionOffset = ((_o.GravityDirection != null) ? TGravityDirectionUnion.Pack(builder, _o.GravityDirection) : 0);
		StringOffset lerpCurveOffset = ((_o.LerpCurve == null) ? default(StringOffset) : builder.CreateString(_o.LerpCurve));
		return CreateIAdjustPlayerCameraGravity(builder, gravityDirection_type, gravityDirectionOffset, _o.LerpTime, lerpCurveOffset);
	}
}
