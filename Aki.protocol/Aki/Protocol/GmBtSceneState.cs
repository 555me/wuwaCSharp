using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GmBtSceneState : IMessage<GmBtSceneState>, IMessage, IEquatable<GmBtSceneState>, IDeepCloneable<GmBtSceneState>, IBufferMessage
{
	private static readonly MessageParser<GmBtSceneState> _parser = new MessageParser<GmBtSceneState>((Func<GmBtSceneState>)(() => new GmBtSceneState()));

	private UnknownFieldSet _unknownFields;

	public const int DungeonIdFieldNumber = 1;

	private int dungeonId_;

	public const int SubLevelsFieldNumber = 2;

	private static readonly Codec<string, int> _map_subLevels_codec = new Codec<string, int>(FieldCodec.ForString(10u, ""), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<string, int> subLevels_ = new MapField<string, int>();

	public const int SubLevelVisibilityFieldNumber = 3;

	private static readonly Codec<string, bool> _map_subLevelVisibility_codec = new Codec<string, bool>(FieldCodec.ForString(10u, ""), FieldCodec.ForBool(16u, false), 26u);

	private readonly MapField<string, bool> subLevelVisibility_ = new MapField<string, bool>();

	public const int SubLevelSwitchPermissionFieldNumber = 4;

	private static readonly Codec<string, bool> _map_subLevelSwitchPermission_codec = new Codec<string, bool>(FieldCodec.ForString(10u, ""), FieldCodec.ForBool(16u, false), 34u);

	private readonly MapField<string, bool> subLevelSwitchPermission_ = new MapField<string, bool>();

	public const int DataLayersFieldNumber = 5;

	private static readonly Codec<int, bool> _map_dataLayers_codec = new Codec<int, bool>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForBool(16u, false), 42u);

	private readonly MapField<int, bool> dataLayers_ = new MapField<int, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GmBtSceneState> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DungeonId
	{
		get
		{
			return dungeonId_;
		}
		set
		{
			dungeonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, int> SubLevels => subLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, bool> SubLevelVisibility => subLevelVisibility_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, bool> SubLevelSwitchPermission => subLevelSwitchPermission_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, bool> DataLayers => dataLayers_;

	public static GmBtSceneState Create()
	{
		return new GmBtSceneState();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmBtSceneState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmBtSceneState(GmBtSceneState other)
		: this()
	{
		dungeonId_ = other.dungeonId_;
		subLevels_ = other.subLevels_.Clone();
		subLevelVisibility_ = other.subLevelVisibility_.Clone();
		subLevelSwitchPermission_ = other.subLevelSwitchPermission_.Clone();
		dataLayers_ = other.dataLayers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmBtSceneState Clone()
	{
		return new GmBtSceneState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmBtSceneState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmBtSceneState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DungeonId != other.DungeonId)
		{
			return false;
		}
		if (!SubLevels.Equals(other.SubLevels))
		{
			return false;
		}
		if (!SubLevelVisibility.Equals(other.SubLevelVisibility))
		{
			return false;
		}
		if (!SubLevelSwitchPermission.Equals(other.SubLevelSwitchPermission))
		{
			return false;
		}
		if (!DataLayers.Equals(other.DataLayers))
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
		if (DungeonId != 0)
		{
			num ^= DungeonId.GetHashCode();
		}
		num ^= ((object)SubLevels).GetHashCode();
		num ^= ((object)SubLevelVisibility).GetHashCode();
		num ^= ((object)SubLevelSwitchPermission).GetHashCode();
		num ^= ((object)DataLayers).GetHashCode();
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
		if (DungeonId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DungeonId);
		}
		subLevels_.WriteTo(ref output, _map_subLevels_codec);
		subLevelVisibility_.WriteTo(ref output, _map_subLevelVisibility_codec);
		subLevelSwitchPermission_.WriteTo(ref output, _map_subLevelSwitchPermission_codec);
		dataLayers_.WriteTo(ref output, _map_dataLayers_codec);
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
		if (DungeonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DungeonId);
		}
		num += subLevels_.CalculateSize(_map_subLevels_codec);
		num += subLevelVisibility_.CalculateSize(_map_subLevelVisibility_codec);
		num += subLevelSwitchPermission_.CalculateSize(_map_subLevelSwitchPermission_codec);
		num += dataLayers_.CalculateSize(_map_dataLayers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmBtSceneState other)
	{
		if (other != null)
		{
			if (other.DungeonId != 0)
			{
				DungeonId = other.DungeonId;
			}
			subLevels_.MergeFrom((IDictionary<string, int>)other.subLevels_);
			subLevelVisibility_.MergeFrom((IDictionary<string, bool>)other.subLevelVisibility_);
			subLevelSwitchPermission_.MergeFrom((IDictionary<string, bool>)other.subLevelSwitchPermission_);
			dataLayers_.MergeFrom((IDictionary<int, bool>)other.dataLayers_);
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
				DungeonId = input.ReadInt32();
				break;
			case 18u:
				subLevels_.AddEntriesFrom(ref input, _map_subLevels_codec);
				break;
			case 26u:
				subLevelVisibility_.AddEntriesFrom(ref input, _map_subLevelVisibility_codec);
				break;
			case 34u:
				subLevelSwitchPermission_.AddEntriesFrom(ref input, _map_subLevelSwitchPermission_codec);
				break;
			case 42u:
				dataLayers_.AddEntriesFrom(ref input, _map_dataLayers_codec);
				break;
			}
		}
	}
}
