using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CameraParamInfo : IMessage<CameraParamInfo>, IMessage, IEquatable<CameraParamInfo>, IDeepCloneable<CameraParamInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CameraModeFieldNumber = 1;

	private int cameraMode_;

	public const int PitchValueFieldNumber = 2;

	private float pitchValue_;

	public const int YawValueFieldNumber = 3;

	private float yawValue_;

	public const int RollValueFieldNumber = 4;

	private float rollValue_;

	public const int PosXFieldNumber = 5;

	private float posX_;

	public const int PosYFieldNumber = 6;

	private float posY_;

	public const int PosZFieldNumber = 7;

	private float posZ_;

	public const int FovFieldNumber = 8;

	private int fov_;

	public const int FocusDistanceFieldNumber = 9;

	private int focusDistance_;

	public const int BlurRadiusFieldNumber = 10;

	private int blurRadius_;

	public const int CameraTiltAngleFieldNumber = 11;

	private int cameraTiltAngle_;

	public const int WeatherFieldNumber = 12;

	private int weather_;

	public const int AtmosphereFieldNumber = 13;

	private int atmosphere_;

	public const int WindDirectionFieldNumber = 14;

	private int windDirection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CameraMode
	{
		get
		{
			return cameraMode_;
		}
		set
		{
			cameraMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PitchValue
	{
		get
		{
			return pitchValue_;
		}
		set
		{
			pitchValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float YawValue
	{
		get
		{
			return yawValue_;
		}
		set
		{
			yawValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RollValue
	{
		get
		{
			return rollValue_;
		}
		set
		{
			rollValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosX
	{
		get
		{
			return posX_;
		}
		set
		{
			posX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosY
	{
		get
		{
			return posY_;
		}
		set
		{
			posY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosZ
	{
		get
		{
			return posZ_;
		}
		set
		{
			posZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Fov
	{
		get
		{
			return fov_;
		}
		set
		{
			fov_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FocusDistance
	{
		get
		{
			return focusDistance_;
		}
		set
		{
			focusDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BlurRadius
	{
		get
		{
			return blurRadius_;
		}
		set
		{
			blurRadius_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CameraTiltAngle
	{
		get
		{
			return cameraTiltAngle_;
		}
		set
		{
			cameraTiltAngle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Weather
	{
		get
		{
			return weather_;
		}
		set
		{
			weather_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Atmosphere
	{
		get
		{
			return atmosphere_;
		}
		set
		{
			atmosphere_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WindDirection
	{
		get
		{
			return windDirection_;
		}
		set
		{
			windDirection_ = value;
		}
	}

	public static CameraParamInfo Create()
	{
		return new CameraParamInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraParamInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraParamInfo(CameraParamInfo other)
		: this()
	{
		cameraMode_ = other.cameraMode_;
		pitchValue_ = other.pitchValue_;
		yawValue_ = other.yawValue_;
		rollValue_ = other.rollValue_;
		posX_ = other.posX_;
		posY_ = other.posY_;
		posZ_ = other.posZ_;
		fov_ = other.fov_;
		focusDistance_ = other.focusDistance_;
		blurRadius_ = other.blurRadius_;
		cameraTiltAngle_ = other.cameraTiltAngle_;
		weather_ = other.weather_;
		atmosphere_ = other.atmosphere_;
		windDirection_ = other.windDirection_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraParamInfo Clone()
	{
		return new CameraParamInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CameraParamInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CameraParamInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CameraMode != other.CameraMode)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PitchValue, other.PitchValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(YawValue, other.YawValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RollValue, other.RollValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosX, other.PosX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosY, other.PosY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosZ, other.PosZ))
		{
			return false;
		}
		if (Fov != other.Fov)
		{
			return false;
		}
		if (FocusDistance != other.FocusDistance)
		{
			return false;
		}
		if (BlurRadius != other.BlurRadius)
		{
			return false;
		}
		if (CameraTiltAngle != other.CameraTiltAngle)
		{
			return false;
		}
		if (Weather != other.Weather)
		{
			return false;
		}
		if (Atmosphere != other.Atmosphere)
		{
			return false;
		}
		if (WindDirection != other.WindDirection)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CameraMode != 0)
		{
			num ^= CameraMode.GetHashCode();
		}
		if (PitchValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PitchValue);
		}
		if (YawValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(YawValue);
		}
		if (RollValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RollValue);
		}
		if (PosX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosX);
		}
		if (PosY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosY);
		}
		if (PosZ != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosZ);
		}
		if (Fov != 0)
		{
			num ^= Fov.GetHashCode();
		}
		if (FocusDistance != 0)
		{
			num ^= FocusDistance.GetHashCode();
		}
		if (BlurRadius != 0)
		{
			num ^= BlurRadius.GetHashCode();
		}
		if (CameraTiltAngle != 0)
		{
			num ^= CameraTiltAngle.GetHashCode();
		}
		if (Weather != 0)
		{
			num ^= Weather.GetHashCode();
		}
		if (Atmosphere != 0)
		{
			num ^= Atmosphere.GetHashCode();
		}
		if (WindDirection != 0)
		{
			num ^= WindDirection.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (CameraMode != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CameraMode);
		}
		if (PitchValue != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(PitchValue);
		}
		if (YawValue != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(YawValue);
		}
		if (RollValue != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(RollValue);
		}
		if (PosX != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(PosX);
		}
		if (PosY != 0f)
		{
			output.WriteRawTag((byte)53);
			output.WriteFloat(PosY);
		}
		if (PosZ != 0f)
		{
			output.WriteRawTag((byte)61);
			output.WriteFloat(PosZ);
		}
		if (Fov != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Fov);
		}
		if (FocusDistance != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(FocusDistance);
		}
		if (BlurRadius != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(BlurRadius);
		}
		if (CameraTiltAngle != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CameraTiltAngle);
		}
		if (Weather != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Weather);
		}
		if (Atmosphere != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Atmosphere);
		}
		if (WindDirection != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(WindDirection);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CameraMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CameraMode);
		}
		if (PitchValue != 0f)
		{
			num += 5;
		}
		if (YawValue != 0f)
		{
			num += 5;
		}
		if (RollValue != 0f)
		{
			num += 5;
		}
		if (PosX != 0f)
		{
			num += 5;
		}
		if (PosY != 0f)
		{
			num += 5;
		}
		if (PosZ != 0f)
		{
			num += 5;
		}
		if (Fov != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fov);
		}
		if (FocusDistance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FocusDistance);
		}
		if (BlurRadius != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlurRadius);
		}
		if (CameraTiltAngle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CameraTiltAngle);
		}
		if (Weather != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weather);
		}
		if (Atmosphere != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Atmosphere);
		}
		if (WindDirection != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WindDirection);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CameraParamInfo other)
	{
		if (other != null)
		{
			if (other.CameraMode != 0)
			{
				CameraMode = other.CameraMode;
			}
			if (other.PitchValue != 0f)
			{
				PitchValue = other.PitchValue;
			}
			if (other.YawValue != 0f)
			{
				YawValue = other.YawValue;
			}
			if (other.RollValue != 0f)
			{
				RollValue = other.RollValue;
			}
			if (other.PosX != 0f)
			{
				PosX = other.PosX;
			}
			if (other.PosY != 0f)
			{
				PosY = other.PosY;
			}
			if (other.PosZ != 0f)
			{
				PosZ = other.PosZ;
			}
			if (other.Fov != 0)
			{
				Fov = other.Fov;
			}
			if (other.FocusDistance != 0)
			{
				FocusDistance = other.FocusDistance;
			}
			if (other.BlurRadius != 0)
			{
				BlurRadius = other.BlurRadius;
			}
			if (other.CameraTiltAngle != 0)
			{
				CameraTiltAngle = other.CameraTiltAngle;
			}
			if (other.Weather != 0)
			{
				Weather = other.Weather;
			}
			if (other.Atmosphere != 0)
			{
				Atmosphere = other.Atmosphere;
			}
			if (other.WindDirection != 0)
			{
				WindDirection = other.WindDirection;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				CameraMode = input.ReadInt32();
				break;
			case 21u:
				PitchValue = input.ReadFloat();
				break;
			case 29u:
				YawValue = input.ReadFloat();
				break;
			case 37u:
				RollValue = input.ReadFloat();
				break;
			case 45u:
				PosX = input.ReadFloat();
				break;
			case 53u:
				PosY = input.ReadFloat();
				break;
			case 61u:
				PosZ = input.ReadFloat();
				break;
			case 64u:
				Fov = input.ReadInt32();
				break;
			case 72u:
				FocusDistance = input.ReadInt32();
				break;
			case 80u:
				BlurRadius = input.ReadInt32();
				break;
			case 88u:
				CameraTiltAngle = input.ReadInt32();
				break;
			case 96u:
				Weather = input.ReadInt32();
				break;
			case 104u:
				Atmosphere = input.ReadInt32();
				break;
			case 112u:
				WindDirection = input.ReadInt32();
				break;
			}
		}
	}
}
