using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneGamePlayInfo : IMessage<SceneGamePlayInfo>, IMessage, IEquatable<SceneGamePlayInfo>, IDeepCloneable<SceneGamePlayInfo>, IBufferMessage
{
	private static readonly MessageParser<SceneGamePlayInfo> _parser = new MessageParser<SceneGamePlayInfo>((Func<SceneGamePlayInfo>)(() => new SceneGamePlayInfo()));

	private UnknownFieldSet _unknownFields;

	public const int GamePlayIdFieldNumber = 1;

	private int gamePlayId_;

	public const int IsFirstFieldNumber = 2;

	private bool isFirst_;

	public const int StatusFieldNumber = 3;

	private int status_;

	public const int OpenTimeFieldNumber = 4;

	private uint openTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SceneGamePlayInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GamePlayId
	{
		get
		{
			return gamePlayId_;
		}
		set
		{
			gamePlayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFirst
	{
		get
		{
			return isFirst_;
		}
		set
		{
			isFirst_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OpenTime
	{
		get
		{
			return openTime_;
		}
		set
		{
			openTime_ = value;
		}
	}

	public static SceneGamePlayInfo Create()
	{
		return new SceneGamePlayInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGamePlayInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGamePlayInfo(SceneGamePlayInfo other)
		: this()
	{
		gamePlayId_ = other.gamePlayId_;
		isFirst_ = other.isFirst_;
		status_ = other.status_;
		openTime_ = other.openTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneGamePlayInfo Clone()
	{
		return new SceneGamePlayInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneGamePlayInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneGamePlayInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GamePlayId != other.GamePlayId)
		{
			return false;
		}
		if (IsFirst != other.IsFirst)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (OpenTime != other.OpenTime)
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
		if (GamePlayId != 0)
		{
			num ^= GamePlayId.GetHashCode();
		}
		if (IsFirst)
		{
			num ^= IsFirst.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (OpenTime != 0)
		{
			num ^= OpenTime.GetHashCode();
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
		if (GamePlayId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GamePlayId);
		}
		if (IsFirst)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsFirst);
		}
		if (Status != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Status);
		}
		if (OpenTime != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteUInt32(OpenTime);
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
		if (GamePlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamePlayId);
		}
		if (IsFirst)
		{
			num += 2;
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (OpenTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OpenTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneGamePlayInfo other)
	{
		if (other != null)
		{
			if (other.GamePlayId != 0)
			{
				GamePlayId = other.GamePlayId;
			}
			if (other.IsFirst)
			{
				IsFirst = other.IsFirst;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
			}
			if (other.OpenTime != 0)
			{
				OpenTime = other.OpenTime;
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
				GamePlayId = input.ReadInt32();
				break;
			case 16u:
				IsFirst = input.ReadBool();
				break;
			case 24u:
				Status = input.ReadInt32();
				break;
			case 32u:
				OpenTime = input.ReadUInt32();
				break;
			}
		}
	}
}
