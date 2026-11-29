using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchChangeDiceFaceInfo : IMessage<DiceGameMatchChangeDiceFaceInfo>, IMessage, IEquatable<DiceGameMatchChangeDiceFaceInfo>, IDeepCloneable<DiceGameMatchChangeDiceFaceInfo>, IBufferMessage
{
	private static readonly MessageParser<DiceGameMatchChangeDiceFaceInfo> _parser = new MessageParser<DiceGameMatchChangeDiceFaceInfo>((Func<DiceGameMatchChangeDiceFaceInfo>)(() => new DiceGameMatchChangeDiceFaceInfo()));

	private UnknownFieldSet _unknownFields;

	public const int DiceUnitIncIdFieldNumber = 1;

	private int diceUnitIncId_;

	public const int FaceIndexFieldNumber = 2;

	private int faceIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchChangeDiceFaceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiceUnitIncId
	{
		get
		{
			return diceUnitIncId_;
		}
		set
		{
			diceUnitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FaceIndex
	{
		get
		{
			return faceIndex_;
		}
		set
		{
			faceIndex_ = value;
		}
	}

	public static DiceGameMatchChangeDiceFaceInfo Create()
	{
		return new DiceGameMatchChangeDiceFaceInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchChangeDiceFaceInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchChangeDiceFaceInfo(DiceGameMatchChangeDiceFaceInfo other)
		: this()
	{
		diceUnitIncId_ = other.diceUnitIncId_;
		faceIndex_ = other.faceIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchChangeDiceFaceInfo Clone()
	{
		return new DiceGameMatchChangeDiceFaceInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchChangeDiceFaceInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchChangeDiceFaceInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DiceUnitIncId != other.DiceUnitIncId)
		{
			return false;
		}
		if (FaceIndex != other.FaceIndex)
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
		if (DiceUnitIncId != 0)
		{
			num ^= DiceUnitIncId.GetHashCode();
		}
		if (FaceIndex != 0)
		{
			num ^= FaceIndex.GetHashCode();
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
		if (DiceUnitIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DiceUnitIncId);
		}
		if (FaceIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FaceIndex);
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
		if (DiceUnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiceUnitIncId);
		}
		if (FaceIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaceIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchChangeDiceFaceInfo other)
	{
		if (other != null)
		{
			if (other.DiceUnitIncId != 0)
			{
				DiceUnitIncId = other.DiceUnitIncId;
			}
			if (other.FaceIndex != 0)
			{
				FaceIndex = other.FaceIndex;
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
				DiceUnitIncId = input.ReadInt32();
				break;
			case 16u:
				FaceIndex = input.ReadInt32();
				break;
			}
		}
	}
}
