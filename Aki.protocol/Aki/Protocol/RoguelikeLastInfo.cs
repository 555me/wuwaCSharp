using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoguelikeLastInfo : IMessage<RoguelikeLastInfo>, IMessage, IEquatable<RoguelikeLastInfo>, IDeepCloneable<RoguelikeLastInfo>, IBufferMessage
{
	private static readonly MessageParser<RoguelikeLastInfo> _parser = new MessageParser<RoguelikeLastInfo>((Func<RoguelikeLastInfo>)(() => new RoguelikeLastInfo()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 2;

	private int instId_;

	public const int CurLayerFieldNumber = 3;

	private int curLayer_;

	public const int MaxLayerFieldNumber = 4;

	private int maxLayer_;

	public const int ModeTypeFieldNumber = 5;

	private RogueChallengeModeType modeType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoguelikeLastInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLayer
	{
		get
		{
			return curLayer_;
		}
		set
		{
			curLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLayer
	{
		get
		{
			return maxLayer_;
		}
		set
		{
			maxLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueChallengeModeType ModeType
	{
		get
		{
			return modeType_;
		}
		set
		{
			modeType_ = value;
		}
	}

	public static RoguelikeLastInfo Create()
	{
		return new RoguelikeLastInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeLastInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeLastInfo(RoguelikeLastInfo other)
		: this()
	{
		instId_ = other.instId_;
		curLayer_ = other.curLayer_;
		maxLayer_ = other.maxLayer_;
		modeType_ = other.modeType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeLastInfo Clone()
	{
		return new RoguelikeLastInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeLastInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeLastInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (CurLayer != other.CurLayer)
		{
			return false;
		}
		if (MaxLayer != other.MaxLayer)
		{
			return false;
		}
		if (ModeType != other.ModeType)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (MaxLayer != 0)
		{
			num ^= MaxLayer.GetHashCode();
		}
		if (ModeType != RogueChallengeModeType.None)
		{
			num ^= ModeType.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(InstId);
		}
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurLayer);
		}
		if (MaxLayer != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxLayer);
		}
		if (ModeType != RogueChallengeModeType.None)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)ModeType);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (MaxLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLayer);
		}
		if (ModeType != RogueChallengeModeType.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ModeType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeLastInfo other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.CurLayer != 0)
			{
				CurLayer = other.CurLayer;
			}
			if (other.MaxLayer != 0)
			{
				MaxLayer = other.MaxLayer;
			}
			if (other.ModeType != RogueChallengeModeType.None)
			{
				ModeType = other.ModeType;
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
			case 16u:
				InstId = input.ReadInt32();
				break;
			case 24u:
				CurLayer = input.ReadInt32();
				break;
			case 32u:
				MaxLayer = input.ReadInt32();
				break;
			case 40u:
				ModeType = (RogueChallengeModeType)input.ReadEnum();
				break;
			}
		}
	}
}
