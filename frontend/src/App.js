import logo from "./logo.svg";
import "./App.css";
import { Checkbox, Divider } from "@mui/material";
import { useEffect, useState } from "react";
import { getTodos, toggleTodo } from "./API/todo_api";

const CreateHeader = () => {
  return (
    <div>
      <Divider> Todo Application</Divider>
    </div>
  );
};

const CreateTodo = (name, id, status) => {
  return (
    <div className="todo-class">
      <h1>{name}</h1>
      <Checkbox onClick={() => toggleTodo(id)}> toggle</Checkbox>
    </div>
  );
};

const ListTodos = () => {
  const [todos, setTodos] = useState([]);

  useEffect(() => {
    const loadTodos = async () => {
      const todos = await getTodos();
      setTodos(todos);
    };
    loadTodos();
  }, []);

  return todos.map((todo) => CreateTodo(todo.name, todo._id, todo.status));
};

function App() {
  return (
    <div>
      <CreateHeader></CreateHeader>
      <ListTodos></ListTodos>
    </div>
  );
}

export default App;
