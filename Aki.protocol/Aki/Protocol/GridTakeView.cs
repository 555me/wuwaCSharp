using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GridTakeView : IMessage<GridTakeView>, IMessage, IEquatable<GridTakeView>, IDeepCloneable<GridTakeView>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OldTeamLevelFieldNumber = 1;

	private int oldTeamLevel_;

	public const int NewTeamLevelFieldNumber = 2;

	private int newTeamLevel_;

	public const int EffectsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_effects_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> effects_ = new RepeatedField<int>();

	public const int IndexFieldNumber = 4;

	private int index_;

	public const int PreChangeMoodFieldNumber = 5;

	private int preChangeMood_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OldTeamLevel
	{
		get
		{
			return oldTeamLevel_;
		}
		set
		{
			oldTeamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewTeamLevel
	{
		get
		{
			return newTeamLevel_;
		}
		set
		{
			newTeamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Effects => effects_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PreChangeMood
	{
		get
		{
			return preChangeMood_;
		}
		set
		{
			preChangeMood_ = value;
		}
	}

	public static GridTakeView Create()
	{
		return new GridTakeView();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridTakeView()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridTakeView(GridTakeView other)
		: this()
	{
		oldTeamLevel_ = other.oldTeamLevel_;
		newTeamLevel_ = other.newTeamLevel_;
		effects_ = other.effects_.Clone();
		index_ = other.index_;
		preChangeMood_ = other.preChangeMood_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridTakeView Clone()
	{
		return new GridTakeView(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GridTakeView);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GridTakeView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OldTeamLevel != other.OldTeamLevel)
		{
			return false;
		}
		if (NewTeamLevel != other.NewTeamLevel)
		{
			return false;
		}
		if (!effects_.Equals(other.effects_))
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (PreChangeMood != other.PreChangeMood)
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
		if (OldTeamLevel != 0)
		{
			num ^= OldTeamLevel.GetHashCode();
		}
		if (NewTeamLevel != 0)
		{
			num ^= NewTeamLevel.GetHashCode();
		}
		num ^= ((object)effects_).GetHashCode();
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (PreChangeMood != 0)
		{
			num ^= PreChangeMood.GetHashCode();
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
		if (OldTeamLevel != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(OldTeamLevel);
		}
		if (NewTeamLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(NewTeamLevel);
		}
		effects_.WriteTo(ref output, _repeated_effects_codec);
		if (Index != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Index);
		}
		if (PreChangeMood != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PreChangeMood);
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
		if (OldTeamLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldTeamLevel);
		}
		if (NewTeamLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewTeamLevel);
		}
		num += effects_.CalculateSize(_repeated_effects_codec);
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (PreChangeMood != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreChangeMood);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GridTakeView other)
	{
		if (other != null)
		{
			if (other.OldTeamLevel != 0)
			{
				OldTeamLevel = other.OldTeamLevel;
			}
			if (other.NewTeamLevel != 0)
			{
				NewTeamLevel = other.NewTeamLevel;
			}
			effects_.Add((IEnumerable<int>)other.effects_);
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.PreChangeMood != 0)
			{
				PreChangeMood = other.PreChangeMood;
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
				OldTeamLevel = input.ReadInt32();
				break;
			case 16u:
				NewTeamLevel = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				effects_.AddEntriesFrom(ref input, _repeated_effects_codec);
				break;
			case 32u:
				Index = input.ReadInt32();
				break;
			case 40u:
				PreChangeMood = input.ReadInt32();
				break;
			}
		}
	}
}
