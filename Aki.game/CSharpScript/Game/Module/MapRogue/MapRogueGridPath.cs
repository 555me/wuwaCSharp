using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGridPath : UiPanelBase
{
	public readonly Dictionary<EShapeType, string> shapeTypeMap = new Dictionary<EShapeType, string>
	{
		{
			EShapeType.UpDown,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraight1.SP_RoadStraight1"
		},
		{
			EShapeType.DownUp,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraight1.SP_RoadStraight1"
		},
		{
			EShapeType.LeftRight,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraight2.SP_RoadStraight2"
		},
		{
			EShapeType.RightLeft,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraight2.SP_RoadStraight2"
		},
		{
			EShapeType.UpRight,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner1.SP_RoadCorner1"
		},
		{
			EShapeType.RightUp,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner1.SP_RoadCorner1"
		},
		{
			EShapeType.UpLeft,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner3.SP_RoadCorner3"
		},
		{
			EShapeType.LeftUp,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner3.SP_RoadCorner3"
		},
		{
			EShapeType.DownRight,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner4.SP_RoadCorner4"
		},
		{
			EShapeType.RightDown,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner4.SP_RoadCorner4"
		},
		{
			EShapeType.DownLeft,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner2.SP_RoadCorner2"
		},
		{
			EShapeType.LeftDown,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCorner2.SP_RoadCorner2"
		}
	};

	public readonly Dictionary<EShapeType, string> shapeArrowTypeMap = new Dictionary<EShapeType, string>
	{
		{
			EShapeType.UpDown,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraightArrow1.SP_RoadStraightArrow1"
		},
		{
			EShapeType.DownUp,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraightArrow2.SP_RoadStraightArrow2"
		},
		{
			EShapeType.LeftRight,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraightArrow4.SP_RoadStraightArrow4"
		},
		{
			EShapeType.RightLeft,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadStraightArrow3.SP_RoadStraightArrow3"
		},
		{
			EShapeType.UpRight,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow3a.SP_RoadCornerArrow3a"
		},
		{
			EShapeType.RightUp,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow4a.SP_RoadCornerArrow4a"
		},
		{
			EShapeType.UpLeft,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow1.SP_RoadCornerArrow1"
		},
		{
			EShapeType.LeftUp,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow4.SP_RoadCornerArrow4"
		},
		{
			EShapeType.DownRight,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow3.SP_RoadCornerArrow3"
		},
		{
			EShapeType.RightDown,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow2.SP_RoadCornerArrow2"
		},
		{
			EShapeType.DownLeft,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow1a.SP_RoadCornerArrow1a"
		},
		{
			EShapeType.LeftDown,
			"/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/MapArrow/SP_RoadCornerArrow2a.SP_RoadCornerArrow2a"
		}
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	protected override void OnStart()
	{
	}

	public void SetShape(EShapeType shape, bool useArrow)
	{
		if (useArrow)
		{
			SetBgSprite(shapeArrowTypeMap[shape]);
		}
		else
		{
			SetBgSprite(shapeTypeMap[shape]);
		}
	}

	protected void SetBgSprite(string path)
	{
		UUISprite sprite = GetSprite(0);
		SetSpriteByPath(path, sprite, setSize: false);
	}
}
