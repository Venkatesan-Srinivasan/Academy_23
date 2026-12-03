using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace L15;
/*
 *       12
 *       |
 *   --------------
 *   |            |
 *   5            35
 *   |
 *--------
 *|      |
 *3      17
 *

   */
class Node<T> {
   public Node (T value) => Value = value;
   public T Value;
   public Node<T> Left;
   public Node<T> Right;

   // FUNCTION TO PRINT THE VALUE POF EACG NIDE:
   // visitor pattern: specfic pattern to see/ visit every elemet in the datastructure
   public void Visit (Action<T> act) {
      /*
      // call the function by pasing the node itself and the level of the node in the tree
      act (Value); // preorder travesal: root to child
      if (Left != null) Left.Visit (act);
      act (Value); //Inorder traversal: left child to root to right child
      // depth of each node: distance from the ode : 0,1,2
      // height of the node:
      if (Right != null) Right.Visit (act);
      */
      Left?.Visit (act);
      act (Value);
      Right?.Visit (act);
   }
}