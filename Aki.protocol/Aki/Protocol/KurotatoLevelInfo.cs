using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoLevelInfo : IMessage<KurotatoLevelInfo>, IMessage, IEquatable<KurotatoLevelInfo>, IDeepCloneable<KurotatoLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<KurotatoLevelInfo> _parser = new MessageParser<KurotatoLevelInfo>((Func<KurotatoLevelInfo>)(() => new KurotatoLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int IsUnlockFieldNumber = 2;

	private bool isUnlock_;

	public const int UnlockTimeFieldNumber = 3;

	private long unlockTime_;

	public const int IsFinishedFieldNumber = 4;

	private bool isFinished_;

	public const int EndlessLevelInfoFieldNumber = 5;

	private KurotatoEndlessLevelInfo endlessLevelInfo_;

	public const int InstDataFieldNumber = 8;

	private KurotatoInstInfo instData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KurotatoLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinished
	{
		get
		{
			return isFinished_;
		}
		set
		{
			isFinished_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoEndlessLevelInfo EndlessLevelInfo
	{
		get
		{
			return endlessLevelInfo_;
		}
		set
		{
			endlessLevelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoInstInfo InstData
	{
		get
		{
			return instData_;
		}
		set
		{
			instData_ = value;
		}
	}

	public static KurotatoLevelInfo Create()
	{
		return new KurotatoLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoLevelInfo(KurotatoLevelInfo other)
		: this()
	{
		levelId_ = other.levelId_;
		isUnlock_ = other.isUnlock_;
		unlockTime_ = other.unlockTime_;
		isFinished_ = other.isFinished_;
		endlessLevelInfo_ = ((other.endlessLevelInfo_ != null) ? other.endlessLevelInfo_.Clone() : null);
		instData_ = ((other.instData_ != null) ? other.instData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoLevelInfo Clone()
	{
		return new KurotatoLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (IsFinished != other.IsFinished)
		{
			return false;
		}
		if (!object.Equals(EndlessLevelInfo, other.EndlessLevelInfo))
		{
			return false;
		}
		if (!object.Equals(InstData, other.InstData))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (IsFinished)
		{
			num ^= IsFinished.GetHashCode();
		}
		if (endlessLevelInfo_ != null)
		{
			num ^= EndlessLevelInfo.GetHashCode();
		}
		if (instData_ != null)
		{
			num ^= InstData.GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlock);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UnlockTime);
		}
		if (IsFinished)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsFinished);
		}
		if (endlessLevelInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)EndlessLevelInfo);
		}
		if (instData_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)InstData);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (IsFinished)
		{
			num += 2;
		}
		if (endlessLevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndlessLevelInfo);
		}
		if (instData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InstData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoLevelInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelId != 0)
		{
			LevelId = other.LevelId;
		}
		if (other.IsUnlock)
		{
			IsUnlock = other.IsUnlock;
		}
		if (other.UnlockTime != 0L)
		{
			UnlockTime = other.UnlockTime;
		}
		if (other.IsFinished)
		{
			IsFinished = other.IsFinished;
		}
		if (other.endlessLevelInfo_ != null)
		{
			if (endlessLevelInfo_ == null)
			{
				EndlessLevelInfo = new KurotatoEndlessLevelInfo();
			}
			EndlessLevelInfo.MergeFrom(other.EndlessLevelInfo);
		}
		if (other.instData_ != null)
		{
			if (instData_ == null)
			{
				InstData = new KurotatoInstInfo();
			}
			InstData.MergeFrom(other.InstData);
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
			case 8u:
				LevelId = input.ReadInt32();
				break;
			case 16u:
				IsUnlock = input.ReadBool();
				break;
			case 24u:
				UnlockTime = input.ReadInt64();
				break;
			case 32u:
				IsFinished = input.ReadBool();
				break;
			case 42u:
				if (endlessLevelInfo_ == null)
				{
					EndlessLevelInfo = new KurotatoEndlessLevelInfo();
				}
				input.ReadMessage((IMessage)(object)EndlessLevelInfo);
				break;
			case 66u:
				if (instData_ == null)
				{
					InstData = new KurotatoInstInfo();
				}
				input.ReadMessage((IMessage)(object)InstData);
				break;
			}
		}
	}
}
