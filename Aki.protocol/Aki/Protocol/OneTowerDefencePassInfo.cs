using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneTowerDefencePassInfo : IMessage<OneTowerDefencePassInfo>, IMessage, IEquatable<OneTowerDefencePassInfo>, IDeepCloneable<OneTowerDefencePassInfo>, IBufferMessage
{
	private static readonly MessageParser<OneTowerDefencePassInfo> _parser = new MessageParser<OneTowerDefencePassInfo>((Func<OneTowerDefencePassInfo>)(() => new OneTowerDefencePassInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int IsSingleFieldNumber = 2;

	private bool isSingle_;

	public const int PassInfoFieldNumber = 3;

	private TowerDefencePassInfo passInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneTowerDefencePassInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSingle
	{
		get
		{
			return isSingle_;
		}
		set
		{
			isSingle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePassInfo PassInfo
	{
		get
		{
			return passInfo_;
		}
		set
		{
			passInfo_ = value;
		}
	}

	public static OneTowerDefencePassInfo Create()
	{
		return new OneTowerDefencePassInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneTowerDefencePassInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneTowerDefencePassInfo(OneTowerDefencePassInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		isSingle_ = other.isSingle_;
		passInfo_ = ((other.passInfo_ != null) ? other.passInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneTowerDefencePassInfo Clone()
	{
		return new OneTowerDefencePassInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneTowerDefencePassInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneTowerDefencePassInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (IsSingle != other.IsSingle)
		{
			return false;
		}
		if (!object.Equals(PassInfo, other.PassInfo))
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (IsSingle)
		{
			num ^= IsSingle.GetHashCode();
		}
		if (passInfo_ != null)
		{
			num ^= PassInfo.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (IsSingle)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsSingle);
		}
		if (passInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PassInfo);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (IsSingle)
		{
			num += 2;
		}
		if (passInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneTowerDefencePassInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.IsSingle)
		{
			IsSingle = other.IsSingle;
		}
		if (other.passInfo_ != null)
		{
			if (passInfo_ == null)
			{
				PassInfo = new TowerDefencePassInfo();
			}
			PassInfo.MergeFrom(other.PassInfo);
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
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				IsSingle = input.ReadBool();
				break;
			case 26u:
				if (passInfo_ == null)
				{
					PassInfo = new TowerDefencePassInfo();
				}
				input.ReadMessage((IMessage)(object)PassInfo);
				break;
			}
		}
	}
}
