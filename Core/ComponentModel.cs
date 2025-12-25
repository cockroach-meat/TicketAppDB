using System;
using System.Collections.Generic;

namespace TicketApp.Core {
    public class ComponentManager {
        Dictionary<Type, IComponent> components = new();
        Dictionary<Type, Type> registeredComponents = new();

        public ComponentManager(){}

        public ComponentManager(IDictionary<Type, IComponent> _components){
            foreach(var kvp in _components){
                components.Add(kvp.Key, kvp.Value);
            }
        }

        public T GetComponent<T>(){
            return (T)components[typeof(T)];
        }

        public void AddComponent<T>(T component) where T: IComponent {
            component.SetManager(this);
            component.Initialize();
            components.Add(typeof(T), component);
        }

        public void RegisterComponent<T>(Type objType) where T: IComponent {
            registeredComponents.Add(typeof(T), objType);
        }

        public T CreateComponent<T>(object[] args) where T: IComponent {
            var obj = (T)Activator.CreateInstance(registeredComponents[typeof(T)], args);
            obj.SetManager(this);
            obj.Initialize();
            return obj;
        }

        public T CreateComponent<T>() where T: IComponent {
            return CreateComponent<T>(new object[0]);
        }
    }

    public interface IComponent {
        public ComponentManager GetManager();
        public void SetManager(ComponentManager manager);
        public void Initialize();
    }

    public class Component : IComponent {
        ComponentManager manager = null;
        
        public ComponentManager Manager {
            get {
                return manager;
            }
            set {
                if(manager != null) throw new InvalidOperationException();
                manager = value;
            }
        }

        public ComponentManager GetManager(){
            return Manager;
        }

        public void SetManager(ComponentManager manager){
            Manager = manager;
        }

        public virtual void Initialize(){

        }
    }
}