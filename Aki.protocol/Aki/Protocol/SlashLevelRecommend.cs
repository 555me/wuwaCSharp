using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SlashLevelRecommend : IMessage<SlashLevelRecommend>, IMessage, IEquatable<SlashLevelRecommend>, IDeepCloneable<SlashLevelRecommend>, IBufferMessage
{
	private static readonly MessageParser<SlashLevelRecommend> _parser = new MessageParser<SlashLevelRecommend>((Func<SlashLevelRecommend>)(() => new SlashLevelRecommend()));

	private UnknownFieldSet _unknownFields;

	public const int FormationFirstFieldNumber = 1;

	private BattleFormation formationFirst_;

	public const int FormationSecondFieldNumber = 2;

	private BattleFormation formationSecond_;

	public const int UsageFieldNumber = 3;

	private int usage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SlashLevelRecommend> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation FormationFirst
	{
		get
		{
			return formationFirst_;
		}
		set
		{
			formationFirst_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleFormation FormationSecond
	{
		get
		{
			return formationSecond_;
		}
		set
		{
			formationSecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Usage
	{
		get
		{
			return usage_;
		}
		set
		{
			usage_ = value;
		}
	}

	public static SlashLevelRecommend Create()
	{
		return new SlashLevelRecommend();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashLevelRecommend()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashLevelRecommend(SlashLevelRecommend other)
		: this()
	{
		formationFirst_ = ((other.formationFirst_ != null) ? other.formationFirst_.Clone() : null);
		formationSecond_ = ((other.formationSecond_ != null) ? other.formationSecond_.Clone() : null);
		usage_ = other.usage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashLevelRecommend Clone()
	{
		return new SlashLevelRecommend(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SlashLevelRecommend);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SlashLevelRecommend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FormationFirst, other.FormationFirst))
		{
			return false;
		}
		if (!object.Equals(FormationSecond, other.FormationSecond))
		{
			return false;
		}
		if (Usage != other.Usage)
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
		if (formationFirst_ != null)
		{
			num ^= FormationFirst.GetHashCode();
		}
		if (formationSecond_ != null)
		{
			num ^= FormationSecond.GetHashCode();
		}
		if (Usage != 0)
		{
			num ^= Usage.GetHashCode();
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
		if (formationFirst_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FormationFirst);
		}
		if (formationSecond_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)FormationSecond);
		}
		if (Usage != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Usage);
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
		if (formationFirst_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FormationFirst);
		}
		if (formationSecond_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FormationSecond);
		}
		if (Usage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Usage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SlashLevelRecommend other)
	{
		if (other == null)
		{
			return;
		}
		if (other.formationFirst_ != null)
		{
			if (formationFirst_ == null)
			{
				FormationFirst = new BattleFormation();
			}
			FormationFirst.MergeFrom(other.FormationFirst);
		}
		if (other.formationSecond_ != null)
		{
			if (formationSecond_ == null)
			{
				FormationSecond = new BattleFormation();
			}
			FormationSecond.MergeFrom(other.FormationSecond);
		}
		if (other.Usage != 0)
		{
			Usage = other.Usage;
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
			case 10u:
				if (formationFirst_ == null)
				{
					FormationFirst = new BattleFormation();
				}
				input.ReadMessage((IMessage)(object)FormationFirst);
				break;
			case 18u:
				if (formationSecond_ == null)
				{
					FormationSecond = new BattleFormation();
				}
				input.ReadMessage((IMessage)(object)FormationSecond);
				break;
			case 24u:
				Usage = input.ReadInt32();
				break;
			}
		}
	}
}
