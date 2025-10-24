#include "mainwindow.h"
#include "./ui_mainwindow.h"

#include <QMouseEvent>
#include <thread>

MainWindow::MainWindow(QWidget *parent)
    : QMainWindow(parent)
    , ui(new Ui::MainWindow)
    , isRunning(false)
{
    ui->setupUi(this);
    ui->gameWidget->setMouseTracking(true);

    mProjector = new Projector(ui->gameWidget);

    unsigned startXPos = 261;
    unsigned startYPos = 261;

    QPoint Hole(11, 11);

    mGame = new Game(startXPos, startYPos, ui->gameWidget->width(), ui->gameWidget->height(), Hole, mProjector);

    connect(mGame->gameVisualizator, &Visualizator::PrintToWindow, mProjector, &Projector::onPrintToWindow);

    CursorMovement();

    mGame->Start();
}

MainWindow::~MainWindow()
{
    delete ui;
}

void MainWindow::CursorMovement() {
    std::thread cursorMovementThread = std::thread([this]() {
        QPoint mousePos;
        while (true) {
            mousePos = ui->gameWidget->mapFromGlobal(QCursor::pos());
            mGame->cursorMoved(mousePos);
        }
    });

    cursorMovementThread.detach();
}

void MainWindow::mousePressEvent(QMouseEvent *e) {
    auto buttonClicked = e->buttons();

    if (buttonClicked == Qt::LeftButton)
        mGame->leftButtonClicked();

    if (buttonClicked == Qt::RightButton)
        mGame->rightButtonClicked();
}
