using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WorldLevelRegainResponse)]
public sealed class WorldLevelRegainResponse : IMessage<WorldLevelRegainResponse>, IMessage, IEquatable<WorldLevelRegainResponse>, IDeepCloneable<WorldLevelRegainResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int OriginWorldLevelFieldNumber = 4;

	private int originWorldLevel_;

	public const int CurWorldLevelFieldNumber = 8;

	private int curWorldLevel_;

	public const int WorldLevelTimeStampFieldNumber = 1;

	private int worldLevelTimeStamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OriginWorldLevel
	{
		get
		{
			return originWorldLevel_;
		}
		set
		{
			originWorldLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurWorldLevel
	{
		get
		{
			return curWorldLevel_;
		}
		set
		{
			curWorldLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WorldLevelTimeStamp
	{
		get
		{
			return worldLevelTimeStamp_;
		}
		set
		{
			worldLevelTimeStamp_ = value;
		}
	}

	public static WorldLevelRegainResponse Create()
	{
		return new WorldLevelRegainResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldLevelRegainResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldLevelRegainResponse(WorldLevelRegainResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		originWorldLevel_ = other.originWorldLevel_;
		curWorldLevel_ = other.curWorldLevel_;
		worldLevelTimeStamp_ = other.worldLevelTimeStamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WorldLevelRegainResponse Clone()
	{
		return new WorldLevelRegainResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WorldLevelRegainResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WorldLevelRegainResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (OriginWorldLevel != other.OriginWorldLevel)
		{
			return false;
		}
		if (CurWorldLevel != other.CurWorldLevel)
		{
			return false;
		}
		if (WorldLevelTimeStamp != other.WorldLevelTimeStamp)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (OriginWorldLevel != 0)
		{
			num ^= OriginWorldLevel.GetHashCode();
		}
		if (CurWorldLevel != 0)
		{
			num ^= CurWorldLevel.GetHashCode();
		}
		if (WorldLevelTimeStamp != 0)
		{
			num ^= WorldLevelTimeStamp.GetHashCode();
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
		if (WorldLevelTimeStamp != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WorldLevelTimeStamp);
		}
		if (OriginWorldLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(OriginWorldLevel);
		}
		if (CurWorldLevel != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CurWorldLevel);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (OriginWorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginWorldLevel);
		}
		if (CurWorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurWorldLevel);
		}
		if (WorldLevelTimeStamp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldLevelTimeStamp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WorldLevelRegainResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.OriginWorldLevel != 0)
			{
				OriginWorldLevel = other.OriginWorldLevel;
			}
			if (other.CurWorldLevel != 0)
			{
				CurWorldLevel = other.CurWorldLevel;
			}
			if (other.WorldLevelTimeStamp != 0)
			{
				WorldLevelTimeStamp = other.WorldLevelTimeStamp;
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
				WorldLevelTimeStamp = input.ReadInt32();
				break;
			case 32u:
				OriginWorldLevel = input.ReadInt32();
				break;
			case 64u:
				CurWorldLevel = input.ReadInt32();
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
