namespace ProceduralMap;
using System.Drawing;
  
public class BSPNode
  {

    Rectangle node;
    BSPNode leftChild;
    BSPNode RightChild;

    public void Node(Rectangle node)
    {
      if(node.X || node.Y < 1) return;

      if(node.Width > node.Height)
      {
        node.Width - node.X;
        SplitX(node);
      }
      if(node.Height > node.Width)
      {
        node.Height - node.Y;
        SplitY(node);
      }
    }

    public void SplitX(Rectangle node)
    {

    }

    public void SplitY(Rectangle node)
    {

    }
  }
