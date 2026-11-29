using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloorSettingsPb : IMessage<FloorSettingsPb>, IMessage, IEquatable<FloorSettingsPb>, IDeepCloneable<FloorSettingsPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MeshPathFieldNumber = 1;

	private string meshPath_ = "";

	public const int MaterialPathFieldNumber = 2;

	private string materialPath_ = "";

	public const int ScaleXFieldNumber = 3;

	private float scaleX_;

	public const int ScaleYFieldNumber = 4;

	private float scaleY_;

	public const int ShowTimeFieldNumber = 5;

	private float showTime_;

	public const int DisappearTimeFieldNumber = 6;

	private float disappearTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MeshPath
	{
		get
		{
			return meshPath_;
		}
		set
		{
			meshPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MaterialPath
	{
		get
		{
			return materialPath_;
		}
		set
		{
			materialPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScaleX
	{
		get
		{
			return scaleX_;
		}
		set
		{
			scaleX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScaleY
	{
		get
		{
			return scaleY_;
		}
		set
		{
			scaleY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ShowTime
	{
		get
		{
			return showTime_;
		}
		set
		{
			showTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DisappearTime
	{
		get
		{
			return disappearTime_;
		}
		set
		{
			disappearTime_ = value;
		}
	}

	public static FloorSettingsPb Create()
	{
		return new FloorSettingsPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloorSettingsPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloorSettingsPb(FloorSettingsPb other)
		: this()
	{
		meshPath_ = other.meshPath_;
		materialPath_ = other.materialPath_;
		scaleX_ = other.scaleX_;
		scaleY_ = other.scaleY_;
		showTime_ = other.showTime_;
		disappearTime_ = other.disappearTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloorSettingsPb Clone()
	{
		return new FloorSettingsPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloorSettingsPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloorSettingsPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MeshPath != other.MeshPath)
		{
			return false;
		}
		if (MaterialPath != other.MaterialPath)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScaleX, other.ScaleX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScaleY, other.ScaleY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ShowTime, other.ShowTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DisappearTime, other.DisappearTime))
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
		if (MeshPath.Length != 0)
		{
			num ^= MeshPath.GetHashCode();
		}
		if (MaterialPath.Length != 0)
		{
			num ^= MaterialPath.GetHashCode();
		}
		if (ScaleX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScaleX);
		}
		if (ScaleY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScaleY);
		}
		if (ShowTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ShowTime);
		}
		if (DisappearTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DisappearTime);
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
		if (MeshPath.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(MeshPath);
		}
		if (MaterialPath.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(MaterialPath);
		}
		if (ScaleX != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(ScaleX);
		}
		if (ScaleY != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(ScaleY);
		}
		if (ShowTime != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(ShowTime);
		}
		if (DisappearTime != 0f)
		{
			output.WriteRawTag((byte)53);
			output.WriteFloat(DisappearTime);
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
		if (MeshPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MeshPath);
		}
		if (MaterialPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MaterialPath);
		}
		if (ScaleX != 0f)
		{
			num += 5;
		}
		if (ScaleY != 0f)
		{
			num += 5;
		}
		if (ShowTime != 0f)
		{
			num += 5;
		}
		if (DisappearTime != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloorSettingsPb other)
	{
		if (other != null)
		{
			if (other.MeshPath.Length != 0)
			{
				MeshPath = other.MeshPath;
			}
			if (other.MaterialPath.Length != 0)
			{
				MaterialPath = other.MaterialPath;
			}
			if (other.ScaleX != 0f)
			{
				ScaleX = other.ScaleX;
			}
			if (other.ScaleY != 0f)
			{
				ScaleY = other.ScaleY;
			}
			if (other.ShowTime != 0f)
			{
				ShowTime = other.ShowTime;
			}
			if (other.DisappearTime != 0f)
			{
				DisappearTime = other.DisappearTime;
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
			case 10u:
				MeshPath = input.ReadString();
				break;
			case 18u:
				MaterialPath = input.ReadString();
				break;
			case 29u:
				ScaleX = input.ReadFloat();
				break;
			case 37u:
				ScaleY = input.ReadFloat();
				break;
			case 45u:
				ShowTime = input.ReadFloat();
				break;
			case 53u:
				DisappearTime = input.ReadFloat();
				break;
			}
		}
	}
}
