using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Observe : MonoBehaviour {

	public Canvas canvas;

	private string startPointTag = "StartPoint";
	private string untaggedTag = "Untagged";
	private Vector3 defaultLeftPosition = new Vector3 (-0.64f,-3.476f, 0f);
	private Vector3 defaultRightPosition = new Vector3 (0.64f,-3.476f, 0f);
	private Vector3 defaultSize = new Vector3 (1f, 1f, 0f);
	private float defaultBoundX;
	float p;

	GameObject prevPlank;
	GameObject activePlank;
	Instantiation inst;

	void Start () {
		prevPlank = GameObject.FindGameObjectWithTag(startPointTag);
		inst = GameObject.FindObjectOfType(typeof(Instantiation)) as Instantiation;
		activePlank = inst.CreatePlank(defaultLeftPosition, defaultSize);
		defaultBoundX = activePlank.GetComponent<BoxCollider2D> ().bounds.size.x;
		p = 1f;
		Score.Init ();
	}

	void Update () {
		if (Input.GetMouseButtonDown (0)) {

			BoxCollider2D bc2d_prev = prevPlank.GetComponent<BoxCollider2D>();
			BoxCollider2D bc2d_cur = activePlank.GetComponent<BoxCollider2D>();
			
			float leftPrevPlankBorder = bc2d_prev.bounds.center.x - bc2d_prev.bounds.extents.x;
			float rightPrevPlankBorder = bc2d_prev.bounds.center.x + bc2d_prev.bounds.extents.x;
			float leftActivePlankBorder = bc2d_cur.bounds.center.x - bc2d_cur.bounds.extents.x;
			float rightActivePlankBorder = bc2d_cur.bounds.center.x + bc2d_cur.bounds.extents.x;
			float outOfBorder = 0f;
			if ( (leftActivePlankBorder < leftPrevPlankBorder) && (rightActivePlankBorder > leftPrevPlankBorder)){
				//Adding 1 score point
				Score.AddScore1();
				canvas.GetComponent<ScoreManage>().RefreshScoreText();
				//Resizing plank
				outOfBorder = Mathf.Abs(leftPrevPlankBorder - leftActivePlankBorder);

				//size, on which plank should be decreased
				float desiredLength = bc2d_cur.bounds.size.x - outOfBorder;

				Vector3 newSize = new Vector3(desiredLength/defaultBoundX, 1f, 1f);

				p *= (desiredLength / bc2d_cur.bounds.size.x);

				//Resizing plank to new size
				activePlank.transform.localScale = newSize;

				//moving to new location
				Vector3 newPos = activePlank.transform.localPosition;
				newPos.x += 0.5f * outOfBorder;
				activePlank.transform.localPosition = newPos;

				prevPlank.tag = untaggedTag;
				prevPlank = activePlank;
				prevPlank.tag = startPointTag;
				//Disabling ability to move
				Destroy(prevPlank.GetComponent<PlankMovement>());

				//Plank that out of border and dropping down
				newPos.x = leftPrevPlankBorder - 0.5f*outOfBorder;
				GameObject droppedPlank = inst.CreatePlank(newPos, new Vector3(outOfBorder/defaultBoundX ,1f,1f));
				droppedPlank.tag = untaggedTag;
				droppedPlank.AddComponent<Rigidbody2D>();
				Destroy(droppedPlank, 1.5f);

				//size of almost created new plank
				Vector3 desiredSize = new Vector3(p, 1f, 1f);
				//Position of new plank
				Vector3 desiredPos;
				if(PlankMovement.direction){
					desiredPos = defaultLeftPosition;
					desiredPos.x -= 0.5f * (defaultBoundX - desiredLength);
				}else{
					desiredPos = defaultRightPosition;
					desiredPos.x += 0.5f * (defaultBoundX - desiredLength);
				}
				desiredPos.y = newPos.y + bc2d_cur.bounds.size.y;

				//creating new instance of plank
				activePlank = inst.CreatePlank(desiredPos, desiredSize);


								
			}else{
				if ((rightActivePlankBorder > rightPrevPlankBorder) && (leftActivePlankBorder < rightPrevPlankBorder)){
					//Adding 1 score point
					Score.AddScore1();
					canvas.GetComponent<ScoreManage>().RefreshScoreText();
					//Resizing plank
					outOfBorder = Mathf.Abs(rightPrevPlankBorder - rightActivePlankBorder);
					float desiredLength = bc2d_cur.bounds.size.x - outOfBorder;

					p *= (desiredLength / bc2d_cur.bounds.size.x);

					Vector3 newSize = new Vector3(desiredLength/defaultBoundX, 1f, 1f);

					//Resizing plank to new size
					activePlank.transform.localScale = newSize;

					//moving to new location
					Vector3 newPos = activePlank.transform.localPosition;
					newPos.x -= 0.5f * outOfBorder;
					activePlank.transform.localPosition = newPos;

					prevPlank.tag = untaggedTag;
					prevPlank = activePlank;
					prevPlank.tag = startPointTag;
					//Disabling ability to move
					Destroy(prevPlank.GetComponent<PlankMovement>());

					//Plank that out of border and dropping down
					newPos.x = rightPrevPlankBorder - 0.5f*outOfBorder;
					GameObject droppedPlank = inst.CreatePlank(newPos, new Vector3(outOfBorder/defaultBoundX ,1f,1f));
					droppedPlank.tag = untaggedTag;
					droppedPlank.AddComponent<Rigidbody2D>();
					Destroy(droppedPlank, 1.5f);

					//size of new plank
					Vector3 desiredSize = new Vector3(p, 1f, 0f);
					//Position of new plank
					Vector3 desiredPos;
					if(PlankMovement.direction){
						desiredPos = defaultLeftPosition;
						desiredPos.x -= 0.5f * (defaultBoundX - desiredLength);
					}else{
						desiredPos = defaultRightPosition;
						desiredPos.x += 0.5f * (defaultBoundX - desiredLength);
					}
					desiredPos.y = newPos.y + bc2d_cur.bounds.size.y;
					//creating new instance of plank
					activePlank = inst.CreatePlank(desiredPos, desiredSize);
				}else{
					//plank placed idealy on previous one
					if((leftPrevPlankBorder <= leftActivePlankBorder) && (rightPrevPlankBorder >= rightActivePlankBorder)){
						//Adding 10 score point for ideal click
						Score.AddScore10();
						canvas.GetComponent<ScoreManage>().RefreshScoreText();
						prevPlank.tag = untaggedTag;
						prevPlank = activePlank;
						prevPlank.tag = startPointTag;
						//Disabling ability to move
						Destroy(prevPlank.GetComponent<PlankMovement>());
						//size of new plank
						Vector3 desiredSize = new Vector3(p, 1f, 0f);
						//Position of new plank
						Vector3 desiredPos;
						if(PlankMovement.direction){
							desiredPos = defaultLeftPosition;
							desiredPos.x -= 0.5f * outOfBorder;
						}else{
							desiredPos = defaultRightPosition;
							desiredPos.x += 0.5f * outOfBorder;
						}
						desiredPos.y = bc2d_cur.transform.localPosition.y + bc2d_cur.bounds.size.y;
						//creating new instance of plank
						activePlank = inst.CreatePlank(desiredPos, desiredSize);

					}else{
						//game over stuff
						if(leftActivePlankBorder > rightPrevPlankBorder || rightActivePlankBorder < leftPrevPlankBorder)
						{
							GetComponent<NewMenu>().LoadLevel(2);
						}
					}
			}
			}
			PlayerTracker.firstStart = false;
		}
	}	
}
