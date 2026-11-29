using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsChallengeInfo : IMessage<SurvivorsChallengeInfo>, IMessage, IEquatable<SurvivorsChallengeInfo>, IDeepCloneable<SurvivorsChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<SurvivorsChallengeInfo> _parser = new MessageParser<SurvivorsChallengeInfo>((Func<SurvivorsChallengeInfo>)(() => new SurvivorsChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int OpenTimeFieldNumber = 2;

	private long openTime_;

	public const int NormalModeInfosFieldNumber = 3;

	private ModeInfo normalModeInfos_;

	public const int InfiniteModeInfosFieldNumber = 4;

	private ModeInfo infiniteModeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SurvivorsChallengeInfo> Parser => _parser;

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
	public long OpenTime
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModeInfo NormalModeInfos
	{
		get
		{
			return normalModeInfos_;
		}
		set
		{
			normalModeInfos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModeInfo InfiniteModeInfos
	{
		get
		{
			return infiniteModeInfos_;
		}
		set
		{
			infiniteModeInfos_ = value;
		}
	}

	public static SurvivorsChallengeInfo Create()
	{
		return new SurvivorsChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsChallengeInfo(SurvivorsChallengeInfo other)
		: this()
	{
		levelId_ = other.levelId_;
		openTime_ = other.openTime_;
		normalModeInfos_ = ((other.normalModeInfos_ != null) ? other.normalModeInfos_.Clone() : null);
		infiniteModeInfos_ = ((other.infiniteModeInfos_ != null) ? other.infiniteModeInfos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsChallengeInfo Clone()
	{
		return new SurvivorsChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsChallengeInfo other)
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
		if (OpenTime != other.OpenTime)
		{
			return false;
		}
		if (!object.Equals(NormalModeInfos, other.NormalModeInfos))
		{
			return false;
		}
		if (!object.Equals(InfiniteModeInfos, other.InfiniteModeInfos))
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
		if (OpenTime != 0L)
		{
			num ^= OpenTime.GetHashCode();
		}
		if (normalModeInfos_ != null)
		{
			num ^= NormalModeInfos.GetHashCode();
		}
		if (infiniteModeInfos_ != null)
		{
			num ^= InfiniteModeInfos.GetHashCode();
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
		if (OpenTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(OpenTime);
		}
		if (normalModeInfos_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)NormalModeInfos);
		}
		if (infiniteModeInfos_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)InfiniteModeInfos);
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
		if (OpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenTime);
		}
		if (normalModeInfos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NormalModeInfos);
		}
		if (infiniteModeInfos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InfiniteModeInfos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsChallengeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelId != 0)
		{
			LevelId = other.LevelId;
		}
		if (other.OpenTime != 0L)
		{
			OpenTime = other.OpenTime;
		}
		if (other.normalModeInfos_ != null)
		{
			if (normalModeInfos_ == null)
			{
				NormalModeInfos = new ModeInfo();
			}
			NormalModeInfos.MergeFrom(other.NormalModeInfos);
		}
		if (other.infiniteModeInfos_ != null)
		{
			if (infiniteModeInfos_ == null)
			{
				InfiniteModeInfos = new ModeInfo();
			}
			InfiniteModeInfos.MergeFrom(other.InfiniteModeInfos);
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
				OpenTime = input.ReadInt64();
				break;
			case 26u:
				if (normalModeInfos_ == null)
				{
					NormalModeInfos = new ModeInfo();
				}
				input.ReadMessage((IMessage)(object)NormalModeInfos);
				break;
			case 34u:
				if (infiniteModeInfos_ == null)
				{
					InfiniteModeInfos = new ModeInfo();
				}
				input.ReadMessage((IMessage)(object)InfiniteModeInfos);
				break;
			}
		}
	}
}
