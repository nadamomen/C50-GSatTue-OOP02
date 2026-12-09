using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class Theoretical_Questions
    {
        #region Q1
        //a) What is the difference between a class and a struct?
        // class stores in heap , supports OOP , better for large files , doesn't  always has parameterless constructor and copying by reference 
        // struct stores in stack , don't support oop , always has parameterless constructor , quick and copying by value

        //b) Why are classes more suitable than structs for large applications?
        // becuse it supports OOP and stored in heap bigger memory

        #endregion
        #region Q2
        //a) Which class is the parent class? Shipment
        //b) Which class is the child class?  ExpressShipment
        //c) What members are inherited by ExpressShipment? the property with name TrackingCode 
        //d) Why is inheritance better than duplicating the same code in multiple classes?
        // profissional , clean and whenever we need to change any thing in the code we'll do it once not many times; 

        #endregion

    }
}
