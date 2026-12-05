using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DarkCoastInfoResponse)]
public sealed class DarkCoastInfoResponse : IMessage<DarkCoastInfoResponse>, IMessage, IEquatable<DarkCoastInfoResponse>, IDeepCloneable<DarkCoastInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int DragonPoolConfFieldNumber = 3;

	private DragonPoolConf dragonPoolConf_;

	public const int GuardIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_guardIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> guardIds_ = new RepeatedField<int>();

	public const int TreasureBoxDoneFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_treasureBoxDone_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> treasureBoxDone_ = new RepeatedField<int>();

	public const int LevelGainsFieldNumber = 2;

	private int levelGains_;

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
	public DragonPoolConf DragonPoolConf
	{
		get
		{
			return dragonPoolConf_;
		}
		set
		{
			dragonPoolConf_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GuardIds => guardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TreasureBoxDone => treasureBoxDone_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelGains
	{
		get
		{
			return levelGains_;
		}
		set
		{
			levelGains_ = value;
		}
	}

	public static DarkCoastInfoResponse Create()
	{
		return new DarkCoastInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DarkCoastInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DarkCoastInfoResponse(DarkCoastInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		dragonPoolConf_ = ((other.dragonPoolConf_ != null) ? other.dragonPoolConf_.Clone() : null);
		guardIds_ = other.guardIds_.Clone();
		treasureBoxDone_ = other.treasureBoxDone_.Clone();
		levelGains_ = other.levelGains_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DarkCoastInfoResponse Clone()
	{
		return new DarkCoastInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DarkCoastInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DarkCoastInfoResponse other)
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
		if (!object.Equals(DragonPoolConf, other.DragonPoolConf))
		{
			return false;
		}
		if (!guardIds_.Equals(other.guardIds_))
		{
			return false;
		}
		if (!treasureBoxDone_.Equals(other.treasureBoxDone_))
		{
			return false;
		}
		if (LevelGains != other.LevelGains)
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
		if (dragonPoolConf_ != null)
		{
			num ^= DragonPoolConf.GetHashCode();
		}
		num ^= ((object)guardIds_).GetHashCode();
		num ^= ((object)treasureBoxDone_).GetHashCode();
		if (LevelGains != 0)
		{
			num ^= LevelGains.GetHashCode();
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
		if (LevelGains != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LevelGains);
		}
		if (dragonPoolConf_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)DragonPoolConf);
		}
		guardIds_.WriteTo(ref output, _repeated_guardIds_codec);
		treasureBoxDone_.WriteTo(ref output, _repeated_treasureBoxDone_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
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
		if (dragonPoolConf_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DragonPoolConf);
		}
		num += guardIds_.CalculateSize(_repeated_guardIds_codec);
		num += treasureBoxDone_.CalculateSize(_repeated_treasureBoxDone_codec);
		if (LevelGains != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGains);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DarkCoastInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.dragonPoolConf_ != null)
		{
			if (dragonPoolConf_ == null)
			{
				DragonPoolConf = new DragonPoolConf();
			}
			DragonPoolConf.MergeFrom(other.DragonPoolConf);
		}
		guardIds_.Add((IEnumerable<int>)other.guardIds_);
		treasureBoxDone_.Add((IEnumerable<int>)other.treasureBoxDone_);
		if (other.LevelGains != 0)
		{
			LevelGains = other.LevelGains;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				LevelGains = input.ReadInt32();
				break;
			case 26u:
				if (dragonPoolConf_ == null)
				{
					DragonPoolConf = new DragonPoolConf();
				}
				input.ReadMessage((IMessage)(object)DragonPoolConf);
				break;
			case 32u:
			case 34u:
				guardIds_.AddEntriesFrom(ref input, _repeated_guardIds_codec);
				break;
			case 112u:
			case 114u:
				treasureBoxDone_.AddEntriesFrom(ref input, _repeated_treasureBoxDone_codec);
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
