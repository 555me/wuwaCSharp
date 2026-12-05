using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BabelActivityInstInfoNotify)]
public sealed class BabelActivityInstInfoNotify : IMessage<BabelActivityInstInfoNotify>, IMessage, IEquatable<BabelActivityInstInfoNotify>, IDeepCloneable<BabelActivityInstInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 11;

	private int levelId_;

	public const int UseReviveCountFieldNumber = 6;

	private int useReviveCount_;

	public const int BuffSelectionFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_buffSelection_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> buffSelection_ = new RepeatedField<int>();

	public const int BabelDeTermIdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_babelDeTermId_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> babelDeTermId_ = new RepeatedField<int>();

	public const int RoleCDFieldNumber = 4;

	private int roleCD_;

	public const int CurStarFieldNumber = 7;

	private int curStar_;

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
	public int UseReviveCount
	{
		get
		{
			return useReviveCount_;
		}
		set
		{
			useReviveCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffSelection => buffSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BabelDeTermId => babelDeTermId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleCD
	{
		get
		{
			return roleCD_;
		}
		set
		{
			roleCD_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurStar
	{
		get
		{
			return curStar_;
		}
		set
		{
			curStar_ = value;
		}
	}

	public static BabelActivityInstInfoNotify Create()
	{
		return new BabelActivityInstInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityInstInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityInstInfoNotify(BabelActivityInstInfoNotify other)
		: this()
	{
		levelId_ = other.levelId_;
		useReviveCount_ = other.useReviveCount_;
		buffSelection_ = other.buffSelection_.Clone();
		babelDeTermId_ = other.babelDeTermId_.Clone();
		roleCD_ = other.roleCD_;
		curStar_ = other.curStar_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityInstInfoNotify Clone()
	{
		return new BabelActivityInstInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelActivityInstInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelActivityInstInfoNotify other)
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
		if (UseReviveCount != other.UseReviveCount)
		{
			return false;
		}
		if (!buffSelection_.Equals(other.buffSelection_))
		{
			return false;
		}
		if (!babelDeTermId_.Equals(other.babelDeTermId_))
		{
			return false;
		}
		if (RoleCD != other.RoleCD)
		{
			return false;
		}
		if (CurStar != other.CurStar)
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
		if (UseReviveCount != 0)
		{
			num ^= UseReviveCount.GetHashCode();
		}
		num ^= ((object)buffSelection_).GetHashCode();
		num ^= ((object)babelDeTermId_).GetHashCode();
		if (RoleCD != 0)
		{
			num ^= RoleCD.GetHashCode();
		}
		if (CurStar != 0)
		{
			num ^= CurStar.GetHashCode();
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
		if (RoleCD != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleCD);
		}
		if (UseReviveCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(UseReviveCount);
		}
		if (CurStar != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(CurStar);
		}
		buffSelection_.WriteTo(ref output, _repeated_buffSelection_codec);
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(LevelId);
		}
		babelDeTermId_.WriteTo(ref output, _repeated_babelDeTermId_codec);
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
		if (UseReviveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseReviveCount);
		}
		num += buffSelection_.CalculateSize(_repeated_buffSelection_codec);
		num += babelDeTermId_.CalculateSize(_repeated_babelDeTermId_codec);
		if (RoleCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleCD);
		}
		if (CurStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurStar);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BabelActivityInstInfoNotify other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.UseReviveCount != 0)
			{
				UseReviveCount = other.UseReviveCount;
			}
			buffSelection_.Add((IEnumerable<int>)other.buffSelection_);
			babelDeTermId_.Add((IEnumerable<int>)other.babelDeTermId_);
			if (other.RoleCD != 0)
			{
				RoleCD = other.RoleCD;
			}
			if (other.CurStar != 0)
			{
				CurStar = other.CurStar;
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
			case 32u:
				RoleCD = input.ReadInt32();
				break;
			case 48u:
				UseReviveCount = input.ReadInt32();
				break;
			case 56u:
				CurStar = input.ReadInt32();
				break;
			case 80u:
			case 82u:
				buffSelection_.AddEntriesFrom(ref input, _repeated_buffSelection_codec);
				break;
			case 88u:
				LevelId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				babelDeTermId_.AddEntriesFrom(ref input, _repeated_babelDeTermId_codec);
				break;
			}
		}
	}
}
